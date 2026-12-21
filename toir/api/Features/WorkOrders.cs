using api.Common;
using api.Data;
using api.Data.Models;
using Microsoft.EntityFrameworkCore;
using shared;

namespace api.Features;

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
        
        return app;
    }

    private static async Task<IResult> GetAll(WorkOrderQuery q, ToirContext db)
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
            x.Equipment,
            x.Workshop,
            x.Status,
            x.Type,
            x.Priority,
            x.PlannedStart,
            x.PlannedEnd);
        return Api.Ok(new WorkOrderDetailedResponse( record, statuses, x.MaterialWriteoffs.Select(w => new Writeoffs( w.Id, w.MaterialNavigation.Name, $"{w.Quantity}" )).ToList()));
    }

    private static async Task<IResult> Create(WorkOrderRequest r, ToirContext db)
    {
        if (r.Type == "аварийная" && string.IsNullOrWhiteSpace(r.Reason))
            return Api.Bad("Причина обязательна для аварийной заявки");
        var code = await GetNextNum(db);
        var order = new WorkOrder
        {
            Code = code,
            Equipment = r.EquipmentId,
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
        catch (DbUpdateException ex) 
        {
            return Api.Bad(ex.Message);
        }
        
        return Api.Created(new {order.Id}); 
    }
    private static async Task<IResult> Put(int id, WorkOrderRequest r, ToirContext db)
    {
        var e = await db.WorkOrder.FindAsync(id);
        if (e is null) return Api.NotFound("Не найдено");
        e.Status = r.Status;
        e.OperationStart = r.OpStart;
        
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            return Api.Bad(ex.Message);
        }
        
        return Api.Ok("Обновлено");
    }
    private static async Task<IResult> Delete(int id, ToirContext db)
    {
        var equip = await db.WorkOrder.FindAsync(id);
        if (equip is null) return Api.NotFound("Не найдено");

        var orders = await db.WorkOrders.AnyAsync(w => w.WorkOrder == id && w.Status != "выполнено");
        var records = await db.MaintenanceSchedules.AnyAsync(w => w.WorkOrder == id && w.Status != "закрыто");

        if (orders || records) return Api.Conflict("нельзя удалить");

        equip.Status = "выведено из эксплуатации";
        equip.Decommission = DateOnly.FromDateTime(DateTime.UtcNow);
        
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            return Api.Bad(ex.Message);
        }
        
        return Api.Ok("выведено");
    }
    private static async Task<IResult> Complete(int id, WorkOrderCompleteRequest r, ToirContext db)
    {
        var userId = user.GetUserId();
        var order = await db.WorkOrders.FindAsync(id);
        if (order is null) return Api.NotFound("");
        
        foreach (var material in r.Materials)
        {
            var mat = await db.Materials.FindAsync(material.MaterialId);
            if (mat == null || mat.StockQuantity < material.Quantity)
                return Api.Bad("");
            mat.StockQuantity -= material.Quantity;
            db.MaterialWriteoffs.Add(new MaterialWriteoff
            {
                WorkOrderId = id,
                CreatedBy = userId,
                MaterialId = material.MaterialId,
                Quantity = material.Quantity,
                Price = mat.Price
            });
        }

        order.Status = "выполнена";
        order.ActualEnd = DateTime.UtcNow;
        order.Report = r.Report;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            return Api.Bad(ex.Message);
        }

        return Api.Ok("");
    }

    private static async Task<IResult> Close(int id, ToirContext db)
    {
        var order = await db.WorkOrders.FindAsync(id);
        if (order is null) return Api.NotFound("");

        order.Status = "закрыта";
        await db.SaveChangesAsync();
        return Api.Ok("");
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