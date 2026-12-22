namespace Shared;

public record Api<T>(bool Success, T? Data, string Message, string? ErrorCode = null)
{ 
    public static Api<T> Ok(T data, string message = "Успех") => new (true, data, message);
    public static Api<T> Fail(string message, string erCode) => new (false, default, message, erCode);
}