using System.Text.Json;
using BookReviewer.API.DTOs;

namespace BookReviewer.API.Helpers;

public static class ApiJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>Escreve uma resposta de erro no formato padrão (usado fora dos Controllers).</summary>
    public static async Task WriteErrorAsync(HttpResponse response, int statusCode, string message,
        Dictionary<string, string[]> errors = null, string details = null)
    {
        if (response.HasStarted) return;
        response.StatusCode = statusCode;
        response.ContentType = "application/json; charset=utf-8";
        var body = new ErrorResponse { StatusCode = statusCode, Message = message, Errors = errors, Details = details };
        await response.WriteAsync(JsonSerializer.Serialize(body, Options));
    }
}
