using BookReviewer.UI.DTOs;
using BookReviewer.UI.Infrastructure;
using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Controllers;

[Authorize]
public class ReviewsController(IReviewService reviewService) : AppController
{
    // POST /Reviews/Create (formulário da página de detalhes do livro)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewFormVM form)
    {
        var back = Url.Action("Details", "Books", new { id = form.LivroId }) + "#avaliar";

        if (!ModelState.IsValid)
        {
            KeepForm(form, ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Redirect(back);
        }

        var result = await reviewService.CreateAsync(form.LivroId, new ReviewRequestDto
        {
            Nota = form.Nota.Value,
            Comentario = form.Comentario.Trim()
        });

        if (result.Success)
        {
            Success("Sua avaliação foi publicada. Obrigado por compartilhar!");
            return Redirect(back);
        }

        if (result.IsValidationError)
        {
            KeepForm(form, result.AllMessages());
            return Redirect(back);
        }

        return await HandleApiErrorAsync(result, () => Redirect(back));
    }

    // GET /Reviews/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id, string returnUrl = null)
    {
        var result = await reviewService.GetByIdAsync(id);
        if (!result.Success || result.Data is null)
            return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Mine)));

        var review = result.Data;
        if (review.UsuarioId != User.GetUserId())
            return RedirectToAction("AccessDenied", "Auth");

        return View(new ReviewEditVM
        {
            Id = review.Id,
            LivroId = review.LivroId,
            LivroTitulo = review.LivroTitulo,
            LivroAutor = review.LivroAutor,
            LivroCapaUrl = review.LivroCapaUrl,
            Nota = review.Nota,
            Comentario = review.Comentario,
            ReturnUrl = returnUrl
        });
    }

    // POST /Reviews/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReviewEditVM model)
    {
        if (id != model.Id) return RedirectToAction(nameof(Mine));
        if (!ModelState.IsValid) return View(model);

        var result = await reviewService.UpdateAsync(id, new ReviewRequestDto
        {
            Nota = model.Nota.Value,
            Comentario = model.Comentario.Trim()
        });

        if (result.Success)
        {
            Success("Avaliação atualizada com sucesso.");
            return RedirectToLocal(model.ReturnUrl,
                () => RedirectToAction("Details", "Books", new { id = model.LivroId }));
        }

        if (result.IsValidationError)
        {
            AddApiErrors(ModelState, result);
            return View(model);
        }

        return await HandleApiErrorAsync(result, () => View(model));
    }

    // POST /Reviews/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string returnUrl = null)
    {
        var result = await reviewService.DeleteAsync(id);
        if (result.Success) Success("Avaliação excluída.");
        else if (result.IsUnauthorized || result.IsForbidden || result.IsNotFound)
            return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Mine)));
        else Error(result.Message);

        return RedirectToLocal(returnUrl, () => RedirectToAction(nameof(Mine)));
    }

    // GET /Reviews/Mine
    [HttpGet]
    public async Task<IActionResult> Mine()
    {
        var result = await reviewService.GetMineAsync();
        if (result.IsUnauthorized)
            return await HandleApiErrorAsync(result, () => RedirectToAction("Index", "Home"));

        return View(new MyReviewsVM
        {
            Reviews = result.Success ? result.Data ?? new() : new(),
            ErrorMessage = result.Success ? null : result.Message
        });
    }

    private void KeepForm(ReviewFormVM form, IEnumerable<string> errors)
    {
        TempData[TempDataKeys.ReviewError] = string.Join(" ", errors.Distinct());
        TempData[TempDataKeys.ReviewNota] = form.Nota?.ToString();
        TempData[TempDataKeys.ReviewComentario] = form.Comentario;
    }
}
