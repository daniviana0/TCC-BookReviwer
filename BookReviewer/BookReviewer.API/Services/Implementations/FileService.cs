using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;

namespace BookReviewer.API.Services.Implementations;

public class FileService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor, IConfiguration config) : IFileService
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];

    private string WebRoot => env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");

    public async Task<string> SaveFileAsync(IFormFile file, string folder, string fieldName = "Imagem")
    {
        if (file is null || file.Length == 0)
            throw Invalid(fieldName, "Selecione uma imagem.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw Invalid(fieldName, "Formato de imagem inválido. Use JPG, PNG, WEBP ou GIF.");

        var maxMb = config.GetValue("Uploads:MaxFileSizeMB", 5);
        if (file.Length > maxMb * 1024L * 1024L)
            throw Invalid(fieldName, $"A imagem deve ter no máximo {maxMb} MB.");

        var directory = Path.Combine(WebRoot, "img", folder);
        Directory.CreateDirectory(directory);

        // Nome único e seguro: nunca reaproveita o nome enviado pelo usuário
        var fileName = $"{Guid.NewGuid():N}{extension}";
        await using (var stream = new FileStream(Path.Combine(directory, fileName), FileMode.CreateNew))
        {
            await file.CopyToAsync(stream);
        }

        return $"/img/{folder}/{fileName}";
    }

    public void DeleteFile(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || Uri.IsWellFormedUriString(relativePath, UriKind.Absolute))
            return;

        var imgRoot = Path.GetFullPath(Path.Combine(WebRoot, "img"));
        var fullPath = Path.GetFullPath(Path.Combine(WebRoot,
            relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));

        // Proteção contra path traversal: só apaga dentro de wwwroot/img
        if (!fullPath.StartsWith(imgRoot, StringComparison.OrdinalIgnoreCase)) return;

        if (File.Exists(fullPath)) File.Delete(fullPath);
    }

    public string GetFileUrl(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return null;
        if (Uri.IsWellFormedUriString(relativePath, UriKind.Absolute)) return relativePath;

        var request = httpContextAccessor.HttpContext?.Request;
        if (request is null) return relativePath;

        var path = relativePath.StartsWith('/') ? relativePath : "/" + relativePath;
        return $"{request.Scheme}://{request.Host}{request.PathBase}{path}";
    }

    private static BadRequestException Invalid(string field, string message) =>
        new(message, new Dictionary<string, string[]> { [field] = [message] });
}
