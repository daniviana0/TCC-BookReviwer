using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Controllers;

/// <summary>Tendências simplificada: prateleiras por gênero, sem rankings nem ordenações.</summary>
public class TrendsController(IBookService bookService) : AppController
{
    private const int MaxGeneros = 6;
    private const int LivrosPorGenero = 6;

    public async Task<IActionResult> Index()
    {
        var vm = new TrendsVM();

        var genres = await bookService.GetGenresAsync();
        if (!genres.Success)
        {
            vm.ErrorMessage = genres.Message;
            return View(vm);
        }

        foreach (var genero in (genres.Data ?? new()).Take(MaxGeneros))
        {
            var books = await bookService.GetAllAsync(genre: genero);
            if (books.Success && books.Data?.Count > 0)
                vm.Prateleiras.Add(new GenreShelfVM { Genero = genero, Livros = books.Data.Take(LivrosPorGenero).ToList() });
        }

        return View(vm);
    }
}
