using Microsoft.EntityFrameworkCore;
using Shared;
using ToirApi.Common;
using ToirApi.Data;


namespace ToirApi.Features;

public static class Auth
{
    public static IEndpointRouteBuilder MapAuth(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/auth").WithTags("Auth");

        g.MapPost("/login", Login);
        
        return app;
    }

    private static async Task<IResult> Login(LoginRequest r, ToirContext db)
    {
        var w = await db.Workers.AsNoTracking()
            .Include(x => x.Workshops)
            .Include(x => x.RoleNavigation)
            .FirstOrDefaultAsync(x => x.Email == r.Email);
        if (w is null) return Api.Unauthorized("Неверная почта или пароль");
        if (w.Password != r.Password) return Api.Unauthorized("Неверная почта или пароль");

        return Api.Ok(new LoginResponse(
            $"{w.LastName} {w.FirstName} {w.SecondName}", w.RoleNavigation.Name, w.Workshops.FirstOrDefault()?.Name));
    }
}