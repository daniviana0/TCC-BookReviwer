using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Controllers;

[Authorize]
public class FavoritesController(IFavoriteService favoriteService) : AppController
{
    // GET /Favorites
    public async Task<IActionResult> Index()
    {
        var result = await favoriteService.GetAllAsync();
        if (result.IsUnauthorized)
            return await HandleApiErrorAsync(result, () => RedirectToAction("Index", "Home"));

        return View(new FavoritesVM
        {
            Livros = result.Success ? result.Data ?? new() : new(),
            ErrorMessage = result.Success ? null : result.Message
        });
    }

    // POST /Favorites/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int bookId, string returnUrl = null)
    {
        var result = await favoriteService.AddAsync(bookId);
        if (result.Success) Success("Livro adicionado aos seus favoritos.");
        else if (result.IsUnauthorized) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));
        else Error(result.Message);

        return RedirectToLocal(returnUrl, () => RedirectToAction(nameof(Index)));
    }

    // POST /Favorites/Remove
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int bookId, string returnUrl = null)
    {
        var result = await favoriteService.RemoveAsync(bookId);
        if (result.Success) Success("Livro removido dos favoritos.");
        else if (result.IsUnauthorized) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));
        else Error(result.Message);

        return RedirectToLocal(returnUrl, () => RedirectToAction(nameof(Index)));
    }
}
