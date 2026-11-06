using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Areas.Admin.Controllers;

public class BannersController(IBannerService bannerService) : AdminBaseController
{
    // GET /Admin/Banners
    public async Task<IActionResult> Index()
    {
        var result = await bannerService.GetAllAsync();
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        return View(new AdminBannersIndexVM
        {
            Banners = result.Success ? result.Data ?? new() : new(),
            ErrorMessage = result.Success ? null : result.Message
        });
    }

    // GET /Admin/Banners/Create
    public IActionResult Create() => View("Form", new AdminBannerFormVM());

    // POST /Admin/Banners/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminBannerFormVM model)
    {
        model.Id = null;
        ValidateImage(model.Imagem, nameof(model.Imagem), required: true);
        if (!ModelState.IsValid) return View("Form", model);

        var result = await bannerService.CreateAsync(ToRequest(model));
        if (result.Success)
        {
            Success("Banner cadastrado com sucesso.");
            return RedirectToAction(nameof(Index));
        }

        return await HandleFormErrorAsync(result, model);
    }

    // GET /Admin/Banners/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var result = await bannerService.GetByIdAsync(id);
        if (!result.Success) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        var b = result.Data;
        return View("Form", new AdminBannerFormVM
        {
            Id = b.Id,
            Titulo = b.Titulo,
            Descricao = b.Descricao,
            Link = b.Link,
            Ativo = b.Ativo,
            ImagemAtualUrl = b.ImagemUrl
        });
    }

    // POST /Admin/Banners/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminBannerFormVM model)
    {
        model.Id = id;
        ValidateImage(model.Imagem, nameof(model.Imagem), required: false);
        if (!ModelState.IsValid) return View("Form", model);

        var result = await bannerService.UpdateAsync(id, ToRequest(model));
        if (result.Success)
        {
            Success("Banner atualizado com sucesso.");
            return RedirectToAction(nameof(Index));
        }

        return await HandleFormErrorAsync(result, model);
    }

    // POST /Admin/Banners/Toggle/5 (ativar/desativar)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var result = await bannerService.ToggleAsync(id);
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        if (result.Success) Success(result.Data?.Ativo == true ? "Banner ativado: ele já aparece na Home." : "Banner desativado: ele não aparece mais na Home.");
        else Error(result.Message);
        return RedirectToAction(nameof(Index));
    }

    // POST /Admin/Banners/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await bannerService.DeleteAsync(id);
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        if (result.Success) Success("Banner excluído.");
        else Error(result.Message);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> HandleFormErrorAsync(ApiResult result, AdminBannerFormVM model)
    {
        if (result.IsValidationError)
        {
            AddApiErrors(ModelState, result);
            return View("Form", model);
        }
        return await HandleApiErrorAsync(result, () => View("Form", model));
    }

    private static BannerFormRequestDto ToRequest(AdminBannerFormVM m) => new()
    {
        Titulo = m.Titulo?.Trim(),
        Descricao = m.Descricao?.Trim(),
        Link = m.Link?.Trim(),
        Ativo = m.Ativo,
        Imagem = m.Imagem
    };
}
