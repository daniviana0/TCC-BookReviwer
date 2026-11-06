using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Areas.Admin.Controllers;

/// <summary>Destaque do mês: escolha manual do administrador (sem cálculo automático na UI).</summary>
public class FeaturedBookController(IFeaturedBookService featuredBookService, IBookService bookService) : AdminBaseController
{
    // GET /Admin/FeaturedBook
    public async Task<IActionResult> Index() => View(await BuildAsync(new AdminFeaturedBookVM()));

    // POST /Admin/FeaturedBook
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(AdminFeaturedBookVM model)
    {
        if (!ModelState.IsValid) return View(await BuildAsync(model));

        var result = await featuredBookService.SetAsync(model.LivroId);
        if (result.Success)
        {
            Success($"“{result.Data?.Livro?.Titulo}” agora é o destaque do mês.");
            return RedirectToAction(nameof(Index));
        }

        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        if (result.IsValidationError) AddApiErrors(ModelState, result);
        else ModelState.AddModelError(string.Empty, result.Message);
        return View(await BuildAsync(model));
    }

    private async Task<AdminFeaturedBookVM> BuildAsync(AdminFeaturedBookVM model)
    {
        var atual = await featuredBookService.GetCurrentAsync();
        if (atual.Success) model.Atual = atual.Data;
        else if (!atual.IsNotFound) model.ErrorMessage = atual.Message;   // 404 = ainda não definido

        var books = await bookService.GetAllAsync();
        model.Livros = books.Success ? books.Data ?? new() : new();
        if (!books.Success) model.ErrorMessage ??= books.Message;

        if (model.LivroId == 0 && model.Atual?.Livro is not null)
            model.LivroId = model.Atual.Livro.Id;

        return model;
    }
}
