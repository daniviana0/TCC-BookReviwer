using System.Text.Json.Serialization;

namespace BookReviewer.API.DTOs;

/// <summary>Formato único de erro consumido pelo BookReviewer.UI.</summary>
public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, string[]> Errors { get; set; }

    /// <summary>Somente em Development.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string Details { get; set; }
}
