using BookReviewer.UI.Controllers;
using BookReviewer.UI.Infrastructure;
using BookReviewer.UI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Areas.Admin.Controllers;

/// <summary>
/// Base da área administrativa: rota /Admin/..., acesso restrito ao perfil Administrador.
/// (A API também bloqueia os endpoints: a UI não é a única barreira.)
/// </summary>
[Area("Admin")]
[Authorize(Policy = Policies.Admin)]
public abstract class AdminBaseController : AppController
{
    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
    private const long MaxImageBytes = 5 * 1024 * 1024;

    /// <summary>Validação prévia do upload (a API valida novamente).</summary>
    protected void ValidateImage(IFormFile file, string field, bool required)
    {
        if (file is null || file.Length == 0)
        {
            if (required) ModelState.AddModelError(field, "Selecione uma imagem.");
            return;
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!ImageExtensions.Contains(ext))
            ModelState.AddModelError(field, "Formato inválido. Use JPG, PNG, WEBP ou GIF.");
        else if (file.Length > MaxImageBytes)
            ModelState.AddModelError(field, "A imagem deve ter no máximo 5 MB.");
    }

    /// <summary>401/403 encerram/negam o acesso; demais erros seguem para a própria página.</summary>
    protected static bool IsAuthFailure(ApiResult result) => result.IsUnauthorized || result.IsForbidden;
}
