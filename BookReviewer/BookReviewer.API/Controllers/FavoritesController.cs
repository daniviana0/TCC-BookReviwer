using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.API.Controllers;

[ApiController]
[Route("api/favorites")]
[Produces("application/json")]
[Authorize]
public class FavoritesController(IFavoriteService favoriteService) : ControllerBase
{
    /// <summary>Livros favoritados pelo usuário autenticado.</summary>
    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> GetAll() =>
        Ok(await favoriteService.GetAllAsync(User.GetUserId()));

    /// <summary>Verifica se o livro está nos favoritos.</summary>
    [HttpGet("{bookId:int}")]
    public async Task<ActionResult<FavoriteStatusDto>> GetStatus(int bookId) =>
        Ok(await favoriteService.GetStatusAsync(User.GetUserId(), bookId));

    /// <summary>Adiciona aos favoritos (409 se já estiver).</summary>
    [HttpPost("{bookId:int}")]
    [ProducesResponseType<FavoriteStatusDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Add(int bookId)
    {
        var status = await favoriteService.AddAsync(User.GetUserId(), bookId);
        return Created($"/api/favorites/{bookId}", status);
    }

    /// <summary>Remove dos favoritos.</summary>
    [HttpDelete("{bookId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Remove(int bookId)
    {
        await favoriteService.RemoveAsync(User.GetUserId(), bookId);
        return NoContent();
    }
}
