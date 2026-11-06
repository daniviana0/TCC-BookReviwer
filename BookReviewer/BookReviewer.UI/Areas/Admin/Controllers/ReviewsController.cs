using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Areas.Admin.Controllers;

public class ReviewsController(IReviewService reviewService, IBookService bookService) : AdminBaseController
{
    // GET /Admin/Reviews?livroId=
    public async Task<IActionResult> Index(int? livroId = null)
    {
        var result = await reviewService.GetAllAsync(livroId);
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        var books = await bookService.GetAllAsync();
        return View(new AdminReviewsIndexVM
        {
            Reviews = result.Success ? result.Data ?? new() : new(),
            Livros = books.Success ? books.Data ?? new() : new(),
            LivroId = livroId,
            ErrorMessage = result.Success ? null : result.Message
        });
    }

    // POST /Admin/Reviews/Delete/5 (moderação: o administrador pode excluir qualquer review)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string returnUrl = null)
    {
        var result = await reviewService.DeleteAsync(id);
        if (IsAuthFailure(result)) return await HandleApiErrorAsync(result, () => RedirectToAction(nameof(Index)));

        if (result.Success) Success("Review excluída.");
        else Error(result.Message);
        return RedirectToLocal(returnUrl, () => RedirectToAction(nameof(Index)));
    }
}
