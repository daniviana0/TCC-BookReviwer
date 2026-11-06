using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BookReviewer.UI.Infrastructure;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Implementations;

/// <summary>
/// Base de todos os Services que consomem a BookReviewer.API.
/// - Anexa o Bearer token da Session em cada requisição (nunca no HttpClient compartilhado).
/// - Converte qualquer resposta/erro em ApiResult com mensagem amigável.
/// </summary>
public abstract class BaseApiService
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    protected BaseApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    protected HttpContext HttpContext => _httpContextAccessor.HttpContext;

    protected Task<ApiResult<T>> GetAsync<T>(string endpoint) =>
        SendAsync<T>(HttpMethod.Get, endpoint, null, sendToken: true);

    protected Task<ApiResult<T>> PostAsync<T>(string endpoint, object body, bool sendToken = true) =>
        SendAsync<T>(HttpMethod.Post, endpoint, body is null ? null : JsonContent.Create(body, options: JsonOptions), sendToken);

    protected Task<ApiResult<T>> PutAsync<T>(string endpoint, object body) =>
        SendAsync<T>(HttpMethod.Put, endpoint, JsonContent.Create(body, options: JsonOptions), sendToken: true);

    protected async Task<ApiResult> PostAsync(string endpoint, object body = null) =>
        await SendAsync<object>(HttpMethod.Post, endpoint, body is null ? null : JsonContent.Create(body, options: JsonOptions), sendToken: true);

    protected async Task<ApiResult> DeleteAsync(string endpoint) =>
        await SendAsync<object>(HttpMethod.Delete, endpoint, null, sendToken: true);

    protected async Task<ApiResult> PatchAsync(string endpoint) =>
        await SendAsync<object>(HttpMethod.Patch, endpoint, null, sendToken: true);

    protected Task<ApiResult<T>> PatchAsync<T>(string endpoint) =>
        SendAsync<T>(HttpMethod.Patch, endpoint, null, sendToken: true);

    /// <summary>POST multipart/form-data (cadastros com upload de imagem).</summary>
    protected Task<ApiResult<T>> PostFormAsync<T>(string endpoint, MultipartFormDataContent form) =>
        SendAsync<T>(HttpMethod.Post, endpoint, form, sendToken: true);

    /// <summary>PUT multipart/form-data (edições com upload opcional de imagem).</summary>
    protected Task<ApiResult<T>> PutFormAsync<T>(string endpoint, MultipartFormDataContent form) =>
        SendAsync<T>(HttpMethod.Put, endpoint, form, sendToken: true);

    /// <summary>Monta um formulário multipart com campos de texto e, opcionalmente, um arquivo.</summary>
    protected static MultipartFormDataContent BuildForm(IEnumerable<(string Name, string Value)> fields,
        string fileField = null, IFormFile file = null)
    {
        var form = new MultipartFormDataContent();
        foreach (var (name, value) in fields)
            form.Add(new StringContent(value ?? string.Empty), name);

        if (file is not null && file.Length > 0 && !string.IsNullOrEmpty(fileField))
        {
            var fileContent = new StreamContent(file.OpenReadStream());
            fileContent.Headers.ContentType =
                MediaTypeHeaderValue.TryParse(file.ContentType, out var type) ? type : new MediaTypeHeaderValue("application/octet-stream");
            form.Add(fileContent, fileField, Path.GetFileName(file.FileName));
        }

        return form;
    }

    protected static string Bool(bool value) => value ? "true" : "false";

    protected static string Query(params (string Key, string Value)[] parameters)
    {
        var parts = parameters
            .Where(p => !string.IsNullOrWhiteSpace(p.Value))
            .Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value.Trim())}")
            .ToList();
        return parts.Count == 0 ? string.Empty : "?" + string.Join("&", parts);
    }

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string endpoint, HttpContent content, bool sendToken)
    {
        using var request = new HttpRequestMessage(method, endpoint) { Content = content };

        if (sendToken)
        {
            var token = HttpContext?.Session.GetString(SessionKeys.Token);
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        try
        {
            using var response = await _httpClient.SendAsync(request);
            var status = (int)response.StatusCode;

            if (response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.NoContent || typeof(T) == typeof(object))
                    return ApiResult<T>.Ok(default, status);

                var raw = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(raw))
                    return ApiResult<T>.Ok(default, status);

                var data = JsonSerializer.Deserialize<T>(raw, JsonOptions);
                return ApiResult<T>.Ok(data, status);
            }

            var (apiMessage, errors) = await ReadErrorAsync(response);
            return ApiResult<T>.Fail(status, BuildFriendlyMessage(status, apiMessage), errors);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<T>.Fail(504, "O servidor demorou para responder. Tente novamente em instantes.");
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Fail(503, "Não foi possível conectar ao servidor do BookReviewer. Tente novamente em instantes.");
        }
        catch (JsonException)
        {
            return ApiResult<T>.Fail(502, "Recebemos uma resposta inesperada do servidor. Tente novamente.");
        }
    }

    private static string BuildFriendlyMessage(int status, string apiMessage)
    {
        // Mensagens da API só aparecem para erros de negócio (4xx).
        // Erros 5xx usam sempre texto genérico: nada de detalhes técnicos para o usuário.
        if (status is >= 400 and < 500 && !string.IsNullOrWhiteSpace(apiMessage))
            return apiMessage;

        return status switch
        {
            400 or 422 => "Verifique os dados informados e tente novamente.",
            401 => "Sua sessão expirou. Entre novamente para continuar.",
            403 => "Você não tem permissão para realizar esta ação.",
            404 => "Não encontramos o que você procurava.",
            409 => "Esta operação entra em conflito com dados já existentes.",
            _ => "Ocorreu um erro inesperado. Tente novamente mais tarde."
        };
    }

    /// <summary>Lê o corpo de erro da API: { "message": "...", "errors": { "Campo": ["..."] } }.</summary>
    private static async Task<(string Message, Dictionary<string, string[]> Errors)> ReadErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var raw = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(raw)) return (null, null);

            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return (null, null);

            string message = null;
            if (root.TryGetProperty("message", out var msg) && msg.ValueKind == JsonValueKind.String)
                message = msg.GetString();

            Dictionary<string, string[]> errors = null;
            if (root.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
            {
                errors = new(StringComparer.OrdinalIgnoreCase);
                foreach (var prop in errs.EnumerateObject())
                {
                    errors[prop.Name] = prop.Value.ValueKind == JsonValueKind.Array
                        ? prop.Value.EnumerateArray().Select(v => v.ToString()).ToArray()
                        : [prop.Value.ToString()];
                }
            }

            return (message, errors);
        }
        catch (JsonException)
        {
            return (null, null);
        }
    }
}
