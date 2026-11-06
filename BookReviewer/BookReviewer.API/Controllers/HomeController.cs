using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.API.Controllers;

[ApiController]
[Route("api/home")]
[Produces("application/json")]
public class HomeController(IHomeService homeService) : ControllerBase
{
    /// <summary>Banners, estatísticas, destaque do mês, livros, autores e últimas avaliações.</summary>
    [HttpGet]
    public async Task<ActionResult<HomeDto>> Get() =>
        Ok(await homeService.GetHomeAsync(User.GetUserId()));
}
