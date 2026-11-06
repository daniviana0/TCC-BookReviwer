using BookReviewer.UI.Infrastructure;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BookReviewer.UI.Controllers;

/// <summary>Base dos controllers: tratamento padronizado das respostas da API.</summary>
public abstract class AppController : Controller
{
    protected void Success(string message) => TempData[TempDataKeys.Success] = message;
    protected void Error(string message) => TempData[TempDataKeys.Error] = message;

    /// <summary>401 → login; 403 → acesso negado; 404 → página não encontrada; demais → mensagem + fallback.</summary>
    protected async Task<IActionResult> HandleApiErrorAsync(ApiResult result, Func<IActionResult> fallback)
    {
        switch (result.StatusCode)
        {
            case 401:
                var auth = HttpContext.RequestServices.GetRequiredService<IAuthService>();
                await auth.SignOutAsync();
                Error(result.Message);
                return RedirectToAction("Login", "Auth", new { area = "", returnUrl = CurrentLocalUrl() });
            case 403:
                return RedirectToAction("AccessDenied", "Auth", new { area = "" });
            case 404:
                Response.StatusCode = 404;
                return View("NotFound");
            default:
                Error(string.Join(" ", result.AllMessages()));
                return fallback();
        }
    }

    /// <summary>Copia erros de validação da API para o ModelState (por campo quando possível).</summary>
    protected static void AddApiErrors(ModelStateDictionary modelState, ApiResult result)
    {
        if (result.Errors.Count == 0)
        {
            modelState.AddModelError(string.Empty, result.Message);
            return;
        }

        foreach (var (field, messages) in result.Errors)
            foreach (var message in messages)
                modelState.AddModelError(field ?? string.Empty, message);
    }

    protected IActionResult RedirectToLocal(string returnUrl, Func<IActionResult> fallback) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : fallback();

    protected string CurrentLocalUrl() =>
        Request.Method == HttpMethods.Get ? Request.Path + Request.QueryString : null;
}
