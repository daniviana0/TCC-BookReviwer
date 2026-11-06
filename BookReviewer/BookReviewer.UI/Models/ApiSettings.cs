namespace BookReviewer.UI.Models;

/// <summary>Configuração centralizada da BookReviewer.API (seção "ApiSettings" do appsettings.json).</summary>
public class ApiSettings
{
    public const string SectionName = "ApiSettings";

    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
}
