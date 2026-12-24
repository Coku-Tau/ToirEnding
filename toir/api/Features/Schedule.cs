using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared;
using System.Security.Claims;
using ToirApi.Common;
using ToirApi.Data;
using ToirApi.Data.Models;

namespace ToirApi.Features;

public static class Schedule
{
    public static IEndpointRouteBuilder MapSchedule(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/schedule").WithTags("Schedule");

        g.MapGet("/", GetAll);
        g.MapGet("/upcoming", (int? days, ToirContext db) =>
            GetAll(DateOnly.FromDateTime(DateTime.Today), DateOnly.FromDateTime(DateTime.Today.AddDays(days ?? 7)), db));
        g.MapGet("/overdue", ( ToirContext db) =>
            GetAll(null, DateOnly.FromDateTime(DateTime.Today.AddDays(-1)), db, overdue: true));
        g.MapPost("/", Create);
        g.MapPost("/{id:int}/create-order", CreateOrderFromSchedule);

        return app;
    }
    public static async Task<IResult> GetAll(DateOnly? from, DateOnly? to, ToirContext db, bool overdue = false)
    {
        IQueryable<MaintenanceSchedule> q = db.MaintenanceSchedules.AsNoTracking().Include(x => x.EquipmentNavigation);

        if (from.HasValue)
            q = q.Where(s => s.PlannedDate >= from.Value);
        if (to.HasValue)
            q = q.Where(s => s.PlannedDate <= to.Value);
        if (overdue)
            q = q.Where(s => s.Status != "выполнено" && s.Status != "отменено");

        var list = await q.Select(s => new ScheduleResponse
        (s.Id, s.PlannedDate < DateOnly.FromDateTime(DateTime.Today) && s.Status != "выполнено" ? "просрочено" : s.Status!, 
        s.Equipment, s.EquipmentNavigation.Workshop, s.MaintenanceType, s.PlannedDate, s.Brigade)).ToListAsync();

        return Api.Ok(list);
    }
    private static async Task<IResult> Create(ScheduleRequest r, ToirContext db)
    {
        var s = new MaintenanceSchedule
        {
            Equipment = r.EquipmentId, 
            MaintenanceType = r.TypeId, 
            PlannedDate = r.PlannedDate, 
            Status = "запланировано"
        };
        try
        {
            db.MaintenanceSchedules.Add(s);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Api.Bad("Не удалось создать");
        }

        return Api.Created(new { s.Id });
    }
    private static async Task<IResult> CreateOrderFromSchedule(int id, ToirContext db)
    {
        var r = await db.MaintenanceSchedules.Include(x => x.MaintenanceTypeNavigation)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (r is null) return Api.NotFound();
        if (r.WorkOrder.HasValue)
            return Api.Conflict("Заявка для этой записи графика уже создана");
        var order = new WorkOrderRequest(r.Equipment, r.MaintenanceTypeNavigation.Id, "плановая", $"Плановое ТО по графику: {r.MaintenanceTypeNavigation.Name}",
            "средний", null, r.PlannedDate, r.PlannedDate.AddDays(1));
        var createResult = await WorkOrders.Create(order, db);
        if (createResult is not Microsoft.AspNetCore.Http.HttpResults.Created<Api<CreatedResponse>> created)
            return createResult;

        r.WorkOrder = created.Value.Data.Id;
        r.Status = "назначено";

        await db.SaveChangesAsync();

        return createResult;
    }
}
