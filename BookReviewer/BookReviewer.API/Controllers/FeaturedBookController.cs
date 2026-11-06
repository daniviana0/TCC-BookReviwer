using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.API.Controllers;

[ApiController]
[Route("api/featured-book")]
[Produces("application/json")]
public class FeaturedBookController(IFeaturedBookService featuredBookService) : ControllerBase
{
    /// <summary>Destaque do mês atual (404 se o administrador ainda não definiu).</summary>
    [HttpGet]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FeaturedBookDto>> GetCurrent() =>
        Ok(await featuredBookService.GetCurrentAsync(User.GetUserId())
           ?? throw new NotFoundException("Nenhum livro foi definido como destaque deste mês."));

    /// <summary>[Admin] Define/altera o destaque (mês/ano opcionais; padrão = mês atual).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPut]
    public async Task<ActionResult<FeaturedBookDto>> Set(SetFeaturedBookDto dto) =>
        Ok(await featuredBookService.SetAsync(dto));
}
