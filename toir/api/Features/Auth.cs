using Microsoft.AspNetCore.Identity.Data;

namespace ToirApi.Features;
//ses 2
public static class Auth
{
    public static IEndpointRouteBuilder MapAuth(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/auth").WithTags("Auth");


        return app;
    }
    //private static async Task<IResult> Login(LoginRequest r)
}