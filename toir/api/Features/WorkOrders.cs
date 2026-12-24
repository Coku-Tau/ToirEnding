using ToirApi.Common;
using Microsoft.EntityFrameworkCore;
using Shared;
using ToirApi.Data;
using ToirApi.Data.Models;

namespace ToirApi.Features;

public static class WorkOrders
{
    public static IEndpointRouteBuilder MapWorkOrder(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/work-orders").WithTags("WorkOrders");

        g.MapGet("/", GetAll);
        g.MapGet("/{id:int}", GetById);
        g.MapPost("/", Create);
        g.MapPost("/{id:int}", Put);
        g.MapPost("/{id:int}/complete", Complete);
        g.MapPost("/{id:int}/close", Close);
        
        var r = app.MapGroup("/api").WithTags("Directories");
        r.MapGet("/materials", async (ToirContext db) => Api.Ok(await db.Materials.AsNoTracking()
            .Select(x => new MaterialResponse(x.Id, x.Name, x.Location, x.CurrentQuantity)).ToListAsync()));
        
        r.MapGet("/brigades", async (ToirContext db) => Api.Ok(await db.Brigades.AsNoTracking().Include(x => x.SpecialtyNavigation).Select(
            x => new BrigadeResponse(x.Id, x.Name, x.Code, x.SpecialtyNavigation.Name, x.Workshop)).ToListAsync()));
        
        return app;
    }

    private static async Task<IResult> GetAll([AsParameters] WorkOrderQuery q, ToirContext db)
    {
        IQueryable<WorkOrder> e = db.WorkOrders.AsNoTracking();
        
        if (q.WorkshopId.HasValue)
            e = e.Where(w => w.Workshop == q.WorkshopId);
        
        if (!string.IsNullOrWhiteSpace(q.Status))
            e = e.Where(w => w.Status == q.Status);

        if (!string.IsNullOrWhiteSpace(q.Priority))
            e = e.Where(w => w.Priority == q.Priority);
        
        if (q.StartDate.HasValue) e = e.Where(w => w.PlannedStart >= q.StartDate);
        if (q.EndDate.HasValue) e = e.Where(w => w.PlannedEnd <= q.EndDate);

        var list = await e
            .OrderBy(x => x.Id)
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(x => new WorkOrderResponse(
                x.Id,
                x.Code,
                x.Equipment,
                x.Workshop,
                x.Status,
                x.Type,
                x.Priority,
                x.PlannedStart,
                x.PlannedEnd)).ToListAsync();
        
        return Api.Ok(list);
    }

    private static async Task<IResult> GetById(int id, ToirContext db)
    {
        var x = await db.WorkOrders.AsNoTracking().Include(x => x.MaterialWriteoffs).ThenInclude(x => x.MaterialNavigation)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (x is null) return Api.NotFound();

        var statuses = await db.AuditLogs.AsNoTracking()
            .Where(e => e.EntityType == "work_order" && e.EntityId == e.Id && e.ColumnName == "status")
            .Select(e => new History(e.CreatedAt, e.NewValue)).ToListAsync();

        var record = new WorkOrderResponse(
            x.Id,
            x.Code,
            x.Equipment,
            x.Workshop,
            x.Status,
            x.Type,
            x.Priority,
            x.PlannedStart,
            x.PlannedEnd);
        return Api.Ok(new WorkOrderDetailedResponse( record, statuses, x.MaterialWriteoffs.Select(w => new MaterialResponse( w.Id, w.MaterialNavigation.Name ?? $"{w.Id}", w.MaterialNavigation.Location ?? "цех", w.Quantity)).ToList()));
    }

    public static async Task<IResult> Create(WorkOrderRequest r, ToirContext db)
    {
        if (r.Type == "аварийная" && string.IsNullOrWhiteSpace(r.Reason))
            return Api.Bad("Причина обязательна для аварийной заявки");
        var equipment = await db.Equipment.FirstOrDefaultAsync(e => e.Id == r.EquipmentId);
        if (equipment is null) return Api.NotFound("Оборудование не найдено");
        var code = await GetNextNum(db);
        var order = new WorkOrder
        {
            Code = code,
            Equipment = r.EquipmentId,
            MaintenanceType = r.MaintenanceType,
            Type = r.Type,
            Description = r.Description,
            Priority = r.Priority,
            PlannedStart = r.PlannedStart,
            PlannedEnd = r.PlannedEnd,
            Reason = r.Reason,
            Status = "создана"
        };

        try
        {
            db.WorkOrders.Add(order);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException) 
        {
            return Api.Bad("не удалось");
        }
        
        return Api.Created(new CreatedResponse (order.Id)); 
    }
    private static async Task<IResult> Put(int id, int brigadeId, ToirContext db)
    {
        var e = await db.WorkOrders.FindAsync(id);
        if (e is null) return Api.NotFound();
        if (!await db.Brigades.AnyAsync(b => b.Id == brigadeId)) return Api.NotFound("Бригада не найдена");
        var brigadeCheck = await db.WorkOrders.AsNoTracking().AnyAsync(w
            => w.Brigade == brigadeId &&
               w.Id != e.Id &&
               (w.Status == "назначена" || w.Status == "в работе") &&
               w.PlannedStart < e.PlannedEnd &&
               w.PlannedEnd > e.PlannedStart);

        if (brigadeCheck) return Api.Conflict("Бригада заняты на другой заявке в планируемый период");
        e.Brigade = brigadeId;
        e.Status = "назначена";
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            return Api.Bad("Не удалось назначить бригаду.");
        }
        
        return Api.Ok("Обновлено");
    }
    private static async Task<IResult> Complete(int id, WorkOrderCompleteRequest r, ToirContext db)
    {
        var order = await db.WorkOrders.FindAsync(id);
        if (order is null) return Api.NotFound();
        
        foreach (var material in r.Materials)
        {
            var mat = await db.Materials.FindAsync(material.MaterialId);
            if (mat == null || mat.CurrentQuantity < material.Quantity)
                return Api.Bad($"Недостаточно {mat.Name}");
            mat.CurrentQuantity -= material.Quantity;
            db.MaterialWriteoffs.Add(new MaterialWriteoff
            {
                WorkOrder = id,
                Material = material.MaterialId,
                Quantity = material.Quantity,
                Price = mat.Price.Value
            });
        }

        order.Status = "выполнена";
        order.ActualEnd = DateTime.UtcNow;
        order.Report = r.Report;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Api.Bad("не удалось");
        }

        return Api.Ok(new { order.Id });
    }
    private static async Task<IResult> Close(int id, ToirContext db)
    {
        var order = await db.WorkOrders.FindAsync(id);
        if (order is null) return Api.NotFound();
        if (order.Status == "выполнена")
        {
            order.Status = "закрыта";
            await db.SaveChangesAsync();
            return Api.Ok(new { order.Id });
        }
        return Api.Conflict("Нельзя закрыть невыполненную заявку");
    }
    private static async Task<string> GetNextNum(ToirContext db)
    {
        var year = DateTime.Now.Year;
        var lastCode = await db.WorkOrders.Where(w => w.Code.Contains($"{year}"))
            .Select(w => w.Code)
            .MaxAsync();

        var next = lastCode != null
            ? int.Parse(lastCode.Split('-').Last()) + 1
            : 1;

        return $"Z-{year}-{next:D4}";
    }
}