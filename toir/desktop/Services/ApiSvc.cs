using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Shared;

namespace Desktop.Services;

public static class ApiSvc
{
    private static readonly HttpClient _client = new()
    {
        BaseAddress = new Uri("http://localhost:5162/api/")
    };

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower, PropertyNameCaseInsensitive = true
    };

    public static Task<Api<T>> GetAsync<T>(string url) => SendAsync<T>(() => _client.GetAsync(url));
    public static Task<Api<T>> PostAsync<T>(string url, object data) => SendAsync<T>(() => _client.PostAsJsonAsync(url, data, Json));
    public static Task<Api<T>> PutAsync<T>(string url, object data) => SendAsync<T>(() => _client.PutAsJsonAsync(url, data, Json));
    public static Task<Api<T>> DeleteAsync<T>(string url) => SendAsync<T>(() => _client.DeleteAsync(url));

    private static async Task<Api<T>> SendAsync<T>(Func<Task<HttpResponseMessage>> call)
    {
        try
        {
            var resp = await call();
            var result = await resp.Content.ReadFromJsonAsync<Api<T>>(Json);
            if (result is not null) return result;

            return Api<T>.Fail("Ошибка", resp.StatusCode.ToString());
        }
        catch (Exception ex)
        {
            return Api<T>.Fail($"Ошибка соединения с сервером: {ex.Message}", "NETWORK_ERROR");
        }
    }
}