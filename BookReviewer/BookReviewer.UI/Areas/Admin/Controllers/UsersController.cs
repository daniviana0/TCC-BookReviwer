using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Areas.Admin.Controllers;

public class UsersController(IUserService userService, IReviewService reviewService) : AdminBaseController
{
    // GET /Admin/Users?busca=
    public async Task<IActionResult> Index(string busca = null)
    {
        var result = await userService.GetAllAsync();
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        var usuarios = result.Success ? result.Data ?? new() : new();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            usuarios = usuarios.Where(u =>
                (u.Nome ?? "").Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                (u.Email ?? "").Contains(termo, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return View(new AdminUsersIndexVM
        {
            Usuarios = usuarios,
            Busca = busca,
            ErrorMessage = result.Success ? null : result.Message
        });
    }

    // GET /Admin/Users/Details/{id}
    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return RedirectToAction(nameof(Index));

        var user = await userService.GetByIdAsync(id);
        if (!user.Success) return await HandleApiErrorAsync(user, () => RedirectToAction(nameof(Index)));

        var reviews = await reviewService.GetAllAsync(usuarioId: id);
        return View(new AdminUserDetailsVM
        {
            Usuario = user.Data,
            Reviews = reviews.Success ? reviews.Data ?? new() : new(),
            ReviewsErrorMessage = reviews.Success ? null : reviews.Message
        });
    }

    // POST /Admin/Users/Deactivate/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(string id, string returnUrl = null)
    {
        var result = await userService.DeactivateAsync(id);
        if (result.IsUnauthorized) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        // 403 aqui é regra de negócio (ex.: não desativar administrador): mostra a mensagem da API
        if (result.Success) Success("Usuário desativado. Ele não conseguirá mais entrar no sistema.");
        else Error(result.Message);
        return RedirectToLocal(returnUrl, () => RedirectToAction(nameof(Index)));
    }
}
