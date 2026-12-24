using ToirApi.Common;
using Microsoft.EntityFrameworkCore;
using Shared;
using ToirApi.Data;
using ToirApi.Data.Models;

namespace ToirApi.Features;

public static class Equipments
{
    public static IEndpointRouteBuilder MapEquipment(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/equipment").WithTags("Equipments");

        g.MapGet("/", GetAll);
        g.MapGet("/{id:int}", GetById);
        g.MapPost("/", Create);
        g.MapPut("/{id:int}", Put);
        g.MapDelete("/{id:int}", Delete);
        
        return app;
    }

    private static async Task<IResult> GetAll([AsParameters] EquipmentQuery q, ToirContext db)
    {
        IQueryable<Equipment> e = db.Equipment.AsNoTracking().Include(x => x.TypeNavigation);
        
        if (q.WorkshopId.HasValue)
            e = e.Where(w => w.Workshop == q.WorkshopId);
        
        if (!string.IsNullOrWhiteSpace(q.Status))
            e = e.Where(w => w.Status == q.Status);

        if (!string.IsNullOrWhiteSpace(q.Search))
            e = e.Where(w => w.InventoryNum.Contains(q.Search) || w.TypeNavigation.Model.Contains(q.Search));

        var list = await e
            .OrderBy(x => x.Id)
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(x => new EquipmentResponse(x.Id,
                x.InventoryNum,
                x.Status,
                x.Type,
                x.Workshop,
                x.Commission,
                x.OperationStart)).ToListAsync();
        
        return Api.Ok(list);
    }

    private static async Task<IResult> GetById(int id, ToirContext db)
    {
        var x = await db.Equipment.AsNoTracking().Include(x => x.WorkOrders).FirstOrDefaultAsync(x => x.Id == id);
        if (x is null) return Api.NotFound();

        var statuses = await db.AuditLogs.AsNoTracking()
            .Where(e => e.EntityType == "equipment" && e.EntityId == e.Id && e.ColumnName == "status")
            .Select(e => new History(e.CreatedAt, e.NewValue)).ToListAsync();

        var equip = new EquipmentResponse(x.Id,
            x.InventoryNum,
            x.Status,
            x.Type,
            x.Workshop,
            x.Commission,
            x.OperationStart);
        return Api.Ok(new EquipmentDetailedResponse( equip, statuses, x.WorkOrders.Select(w => new WorkOrderResponse( w.Id, w.Code, w.Equipment, w.Workshop, w.Status, w.Type, w.Priority, w.PlannedStart, w.PlannedEnd)).ToList()));
    }

    private static async Task<IResult> Create(EquipmentRequest r, ToirContext db)
    {
        if (await db.Equipment.AnyAsync(e => e.InventoryNum == r.InventoryNumber))
            return Api.Conflict("инвентарный номер должен быть уникальным");

        if (!await db.Workshops.AnyAsync(w => w.Id == r.WorkshopId))
            return Api.Bad($"Цех {r.WorkshopId} не найден");

        if (r.OpStart.HasValue && r.OpStart < r.ComDate)
            return Api.Bad("Дата ввода в эксплуатацию не может быть позже даты ввода в работу");
        
        var equip = new Equipment
        {
            Workshop = r.WorkshopId,
            InventoryNum = r.InventoryNumber,
            Status = r.Status,
            Commission = r.ComDate, 
            OperationStart = r.OpStart
        };

        try
        {
            db.Equipment.Add(equip);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) 
        {
            return Api.Bad(ex.Message);
        }
        
        return Api.Created(new {equip.Id}); 
    }
    private static async Task<IResult> Put(int id, EquipmentRequest r, ToirContext db)
    {
        var e = await db.Equipment.FindAsync(id);
        if (e is null) return Api.NotFound();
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
        var equip = await db.Equipment.FindAsync(id);
        if (equip is null) return Api.NotFound();

        var orders = await db.WorkOrders.AnyAsync(w => w.Equipment == id && w.Status != "выполнено");
        var records = await db.MaintenanceSchedules.AnyAsync(w => w.Equipment == id && w.Status != "закрыто");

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
}