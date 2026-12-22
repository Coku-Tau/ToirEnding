using Shared;

namespace ToirApi.Common;

public static class Api
{
    public static IResult Ok<T>(T data, string msg = "Успех") => Results.Ok(Api<T>.Ok(data, msg));
    public static IResult Created<T>(T data, string msg = "Создано") => Results.Json(Api<T>.Ok(data, msg), statusCode: 201);
    
    private static IResult Fail(int status, string msg, string erCode) => Results.Json(Api<object?>.Fail(msg, erCode), statusCode: status);
    
    public static IResult Bad( string msg, string erCode = "BAD_REQUEST") => Fail(400, msg, erCode);
    public static IResult Unauthorized( string msg, string erCode = "UNAUTHORIZED") => Fail(401, msg, erCode);
    public static IResult Forbidden( string msg = "Недостаточно прав", string erCode = "FORBIDDEN") => Fail(403, msg, erCode);
    public static IResult NotFound( string msg = "Данные не найдены", string erCode = "NOT_FOUND") => Fail(404, msg, erCode);
    public static IResult Conflict( string msg, string erCode = "CONFLICT") => Fail(409, msg, erCode);
    public static IResult Error(string msg = "Внутренняя ошибка сервера", string erCode = "INTERNAL_ERROR") => Fail(500, msg, erCode);
}