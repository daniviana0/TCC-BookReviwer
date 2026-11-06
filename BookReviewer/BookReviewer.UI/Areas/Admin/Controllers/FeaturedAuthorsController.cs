using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Areas.Admin.Controllers;

public class FeaturedAuthorsController(IFeaturedAuthorService authorService) : AdminBaseController
{
    // GET /Admin/FeaturedAuthors
    public async Task<IActionResult> Index()
    {
        var result = await authorService.GetAllAsync();
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        return View(new AdminAuthorsIndexVM
        {
            Autores = result.Success ? result.Data ?? new() : new(),
            ErrorMessage = result.Success ? null : result.Message
        });
    }

    // GET /Admin/FeaturedAuthors/Create
    public IActionResult Create() => View("Form", new AdminAuthorFormVM());

    // POST /Admin/FeaturedAuthors/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminAuthorFormVM model)
    {
        model.Id = null;
        ValidateImage(model.Imagem, nameof(model.Imagem), required: false);
        if (!ModelState.IsValid) return View("Form", model);

        var result = await authorService.CreateAsync(ToRequest(model));
        if (result.Success)
        {
            Success($"Autor “{model.Nome}” adicionado aos destaques.");
            return RedirectToAction(nameof(Index));
        }

        return await HandleFormErrorAsync(result, model);
    }

    // GET /Admin/FeaturedAuthors/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var result = await authorService.GetByIdAsync(id);
        if (!result.Success) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        var a = result.Data;
        return View("Form", new AdminAuthorFormVM
        {
            Id = a.Id,
            Nome = a.Nome,
            Descricao = a.Descricao,
            Ativo = a.Ativo,
            ImagemAtualUrl = a.ImagemUrl
        });
    }

    // POST /Admin/FeaturedAuthors/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminAuthorFormVM model)
    {
        model.Id = id;
        ValidateImage(model.Imagem, nameof(model.Imagem), required: false);
        if (!ModelState.IsValid) return View("Form", model);

        var result = await authorService.UpdateAsync(id, ToRequest(model));
        if (result.Success)
        {
            Success("Autor em destaque atualizado.");
            return RedirectToAction(nameof(Index));
        }

        return await HandleFormErrorAsync(result, model);
    }

    // POST /Admin/FeaturedAuthors/Toggle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var result = await authorService.ToggleAsync(id);
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        if (result.Success) Success(result.Data?.Ativo == true ? "Autor ativado no carrossel da Home." : "Autor removido do carrossel da Home.");
        else Error(result.Message);
        return RedirectToAction(nameof(Index));
    }

    // POST /Admin/FeaturedAuthors/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await authorService.DeleteAsync(id);
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        if (result.Success) Success("Autor em destaque excluído.");
        else Error(result.Message);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> HandleFormErrorAsync(ApiResult result, AdminAuthorFormVM model)
    {
        if (result.IsValidationError)
        {
            AddApiErrors(ModelState, result);
            return View("Form", model);
        }
        return await HandleApiErrorAsync(result, () => View("Form", model));
    }

    private static FeaturedAuthorFormRequestDto ToRequest(AdminAuthorFormVM m) => new()
    {
        Nome = m.Nome?.Trim(),
        Descricao = m.Descricao?.Trim(),
        Ativo = m.Ativo,
        Imagem = m.Imagem
    };
}
