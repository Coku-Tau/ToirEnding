namespace shared;

public record api<T>(bool Success, T? Data, string Msg, string? ErrorCode = null)
{ 
    public static api<T> Ok(T data, string msg = "Успех") => new (true, data, msg);
    public static api<T> Fail(string msg, string erCode) => new (false, default, msg, erCode);
}