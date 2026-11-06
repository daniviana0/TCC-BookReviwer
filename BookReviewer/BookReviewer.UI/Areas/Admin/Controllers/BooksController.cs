using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Areas.Admin.Controllers;

public class BooksController(IBookService bookService) : AdminBaseController
{
    // GET /Admin/Books?busca=
    public async Task<IActionResult> Index(string busca = null)
    {
        var result = await bookService.GetAllAsync(busca?.Trim());
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        return View(new AdminBooksIndexVM
        {
            Livros = result.Success ? result.Data ?? new() : new(),
            Busca = busca,
            ErrorMessage = result.Success ? null : result.Message
        });
    }

    // GET /Admin/Books/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var book = await bookService.GetByIdAsync(id);
        if (!book.Success) return await HandleApiErrorAsync(book, () => RedirectToAction(nameof(Index)));

        var reviews = await bookService.GetReviewsAsync(id);
        return View(new AdminBookDetailsVM
        {
            Livro = book.Data,
            Reviews = reviews.Success ? reviews.Data ?? new() : new()
        });
    }

    // GET /Admin/Books/Create
    public async Task<IActionResult> Create() =>
        View("Form", await WithGenresAsync(new AdminBookFormVM()));

    // POST /Admin/Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminBookFormVM model)
    {
        model.Id = null;
        ValidateImage(model.Capa, nameof(model.Capa), required: false);
        if (!ModelState.IsValid) return View("Form", await WithGenresAsync(model));

        var result = await bookService.CreateAsync(ToRequest(model));
        if (result.Success)
        {
            Success($"Livro “{result.Data?.Titulo ?? model.Titulo}” cadastrado com sucesso.");
            return RedirectToAction(nameof(Index));
        }

        return await HandleFormErrorAsync(result, model);
    }

    // GET /Admin/Books/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var result = await bookService.GetByIdAsync(id);
        if (!result.Success) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        var b = result.Data;
        return View("Form", await WithGenresAsync(new AdminBookFormVM
        {
            Id = b.Id,
            Titulo = b.Titulo,
            Autor = b.Autor,
            Genero = b.Genero,
            Sinopse = b.Sinopse,
            CapaAtualUrl = b.CapaUrl
        }));
    }

    // POST /Admin/Books/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminBookFormVM model)
    {
        model.Id = id;
        ValidateImage(model.Capa, nameof(model.Capa), required: false);
        if (!ModelState.IsValid) return View("Form", await WithGenresAsync(model));

        var result = await bookService.UpdateAsync(id, ToRequest(model));
        if (result.Success)
        {
            Success("Livro atualizado com sucesso.");
            return RedirectToAction(nameof(Details), new { id });
        }

        return await HandleFormErrorAsync(result, model);
    }

    // POST /Admin/Books/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await bookService.DeleteAsync(id);
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        if (result.Success) Success("Livro excluído. As reviews e favoritos dele também foram removidos.");
        else Error(result.Message);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> HandleFormErrorAsync(ApiResult result, AdminBookFormVM model)
    {
        if (result.IsValidationError)
        {
            AddApiErrors(ModelState, result);
            return View("Form", await WithGenresAsync(model));
        }

        var vm = await WithGenresAsync(model);
        return await HandleApiErrorAsync(result, () => View("Form", vm));
    }

    private async Task<AdminBookFormVM> WithGenresAsync(AdminBookFormVM model)
    {
        var genres = await bookService.GetGenresAsync();
        model.GenerosExistentes = genres.Success ? genres.Data ?? new() : new();
        return model;
    }

    private static BookFormRequestDto ToRequest(AdminBookFormVM m) => new()
    {
        Titulo = m.Titulo?.Trim(),
        Autor = m.Autor?.Trim(),
        Genero = m.Genero?.Trim(),
        Sinopse = m.Sinopse?.Trim(),
        Capa = m.Capa,
        RemoverCapa = m.RemoverCapa
    };
}
