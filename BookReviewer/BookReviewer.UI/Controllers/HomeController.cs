using System.Diagnostics;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Controllers;

public class HomeController(IHomeService homeService) : AppController
{
    public async Task<IActionResult> Index()
    {
        var result = await homeService.GetAsync();
        if (!result.Success || result.Data is null)
            return View(new HomeVM { ErrorMessage = result.Message ?? "Não foi possível carregar o conteúdo da página inicial." });

        var data = result.Data;
        return View(new HomeVM
        {
            Banners = data.Banners?.Where(b => b.Ativo).ToList() ?? new(),
            Estatisticas = data.Estatisticas,
            DestaqueDoMes = data.DestaqueDoMes,
            Livros = data.Livros ?? new(),
            AutoresDestaque = data.AutoresDestaque?.Where(a => a.Ativo).ToList() ?? new(),
            UltimasReviews = data.UltimasReviews ?? new()
        });
    }

    [Route("Home/Status/{code:int}")]
    public IActionResult Status(int code)
    {
        if (code == 404) return View("NotFound");

        return View("Error", new ErrorViewModel
        {
            StatusCode = code,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
