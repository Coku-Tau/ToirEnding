using Microsoft.EntityFrameworkCore;
using Shared;
using System.Security.Claims;
using ToirApi.Common;
using ToirApi.Data;
using ToirApi.Data.Models;

namespace ToirApi.Features;

public static class MaintenanceTypes
{
    public static IEndpointRouteBuilder MapMainTypes(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/maintenance-types").WithTags("MaintenanceType");

        g.MapGet("/", async (ToirContext db) => Api.Ok(await
            db.MaintenanceTypes.AsNoTracking()
            .Select(m => new TypeResponse(m.Id, m.Name, m.Code, true)).ToListAsync()));
        g.MapPost("/", Create);
        g.MapPut("/{id:int}", Update);
        g.MapDelete("/{id:int}/deactivate", Delete);
        return app;
    }
    private static async Task<IResult> Create(TypeRequest r, ToirContext db)
    {
        var type = new MaintenanceType
        {
            Code = r.Code,
            Periodicity = 2,
            PeriodicityUnit = 1
        };
        try
        {
            db.MaintenanceTypes.Add(type);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Api.Bad("Не удалось создать тип ТО, проверьте введенные данные.");
        }
        return Api.Created(new { type.Id });
    }
    private static async Task<IResult> Update(int id, TypeRequest r, ToirContext db)
    {
        var type = await db.MaintenanceTypes.FindAsync(id);
        if (type is null)return Api.NotFound();
        if (!await db.Units.AnyAsync(b => b.Id == r.UnitId)) return Api.NotFound("Единица измерения не найдена");
        type.Code = r.Code;
        type.Periodicity = r.Periodicity;
        type.PeriodicityUnit = r.UnitId;
        //type.RequiresShutdown = r.RequiresShutdown;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Api.Bad("Не удалось изменить тип ТО");
        }
        return Api.Ok("Обновлено");
    }
    private static async Task<IResult> Delete(int id, ToirContext db)
    {
        var type = await db.MaintenanceTypes.FindAsync(id);
        if (type is null)
            return Api.NotFound();

        if (await db.MaintenanceSchedules.AnyAsync(s => s.MaintenanceType == id && (s.Status == "запланировано" || s.Status == "назначено")))
            return Api.Conflict("нельзя деактивировать");

        type.ShutdownRequired = false;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Api.Bad("Не удалось деактивировать тип ТО");
        }
        return Api.Ok("деактивировано");
    }
}
