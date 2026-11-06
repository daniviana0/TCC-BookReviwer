namespace BookReviewer.UI.Models;

/// <summary>
/// Resultado padronizado de qualquer chamada à API.
/// Nunca carrega stack trace: apenas status, mensagem amigável e erros de validação.
/// </summary>
public class ApiResult
{
    public bool Success { get; init; }
    public int StatusCode { get; init; }
    public string Message { get; init; }
    public Dictionary<string, string[]> Errors { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    public bool IsUnauthorized => StatusCode == 401;
    public bool IsForbidden => StatusCode == 403;
    public bool IsNotFound => StatusCode == 404;
    public bool IsValidationError => StatusCode == 400 || StatusCode == 409 || StatusCode == 422;

    /// <summary>Mensagens de validação ou, se não houver, a mensagem principal.</summary>
    public IEnumerable<string> AllMessages()
    {
        var validation = Errors.SelectMany(e => e.Value).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();
        if (validation.Count > 0) return validation;
        return string.IsNullOrWhiteSpace(Message) ? [] : [Message];
    }

    public static ApiResult Ok(int statusCode = 200) => new() { Success = true, StatusCode = statusCode };

    public static ApiResult Fail(int statusCode, string message, Dictionary<string, string[]> errors = null) => new()
    {
        Success = false,
        StatusCode = statusCode,
        Message = message,
        Errors = errors ?? new(StringComparer.OrdinalIgnoreCase)
    };
}

public class ApiResult<T> : ApiResult
{
    public T Data { get; init; }

    public static ApiResult<T> Ok(T data, int statusCode = 200) => new() { Success = true, StatusCode = statusCode, Data = data };

    public static new ApiResult<T> Fail(int statusCode, string message, Dictionary<string, string[]> errors = null) => new()
    {
        Success = false,
        StatusCode = statusCode,
        Message = message,
        Errors = errors ?? new(StringComparer.OrdinalIgnoreCase)
    };
}
