using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;

namespace ToirApi.Common;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is BadHttpRequestException badRequest)
        {
            var msg = badRequest.InnerException is JsonException jsonEx
                ? $"Ошибка формата в поле '{jsonEx.Path}': некорректное значение."
                : "Некорректный формат тела запроса.";
            await Api.Bad(msg, "INVALID_JSON").ExecuteAsync(context);
            return true;
        }
        _logger.LogError(exception, "Необработанное исключение: {Message}", exception.Message);
        await Api.Error("Внутренняя ошибка сервера.").ExecuteAsync(context);
        return true;
    }
}