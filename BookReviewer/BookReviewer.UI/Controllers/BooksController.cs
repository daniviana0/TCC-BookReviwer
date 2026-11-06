using BookReviewer.UI.Infrastructure;
using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Controllers;

public class BooksController(IBookService bookService) : AppController
{
    // GET /Books?busca=...&genero=...
    public async Task<IActionResult> Index(string busca = null, string genero = null)
    {
        var vm = new BooksIndexVM { Busca = busca?.Trim(), GeneroSelecionado = genero };

        var books = await bookService.GetAllAsync(vm.Busca, genero);
        if (books.Success) vm.Livros = books.Data ?? new();
        else vm.ErrorMessage = books.Message;

        var genres = await bookService.GetGenresAsync();
        if (genres.Success) vm.Generos = genres.Data ?? new();

        return View(vm);
    }

    // GET /Books/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var book = await bookService.GetByIdAsync(id);
        if (!book.Success || book.Data is null)
            return await HandleApiErrorAsync(book, () => RedirectToAction(nameof(Index)));

        var vm = new BookDetailsVM
        {
            Livro = book.Data,
            Form = new ReviewFormVM { LivroId = id }
        };

        var reviews = await bookService.GetReviewsAsync(id);
        if (reviews.Success)
        {
            var all = reviews.Data ?? new();
            var userId = User.GetUserId();
            vm.MinhaReview = userId is null ? null : all.FirstOrDefault(r => r.UsuarioId == userId);
            vm.OutrasReviews = all.Where(r => r != vm.MinhaReview).ToList();
        }
        else
        {
            vm.ReviewsErrorMessage = reviews.Message;
        }

        // Restaura o formulário quando a publicação anterior falhou (Post/Redirect/Get)
        if (TempData[TempDataKeys.ReviewNota] is string nota && int.TryParse(nota, out var n)) vm.Form.Nota = n;
        if (TempData[TempDataKeys.ReviewComentario] is string comentario) vm.Form.Comentario = comentario;

        return View(vm);
    }
}
