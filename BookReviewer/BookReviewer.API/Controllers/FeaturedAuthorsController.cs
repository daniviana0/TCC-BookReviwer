using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.API.Controllers;

[ApiController]
[Route("api/featured-authors")]
[Produces("application/json")]
public class FeaturedAuthorsController(IFeaturedAuthorService authorService) : ControllerBase
{
    /// <summary>Autores em destaque ativos (Home).</summary>
    [HttpGet]
    public async Task<ActionResult<List<FeaturedAuthorDto>>> GetActive() =>
        Ok(await authorService.GetActiveAsync());

    /// <summary>[Admin] Todos os autores em destaque.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("all")]
    public async Task<ActionResult<List<FeaturedAuthorDto>>> GetAll() =>
        Ok(await authorService.GetAllAsync());

    /// <summary>[Admin] Um autor em destaque.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FeaturedAuthorDto>> GetById(int id) =>
        Ok(await authorService.GetByIdAsync(id));

    /// <summary>[Admin] Cria autor em destaque (multipart/form-data; Imagem opcional).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<FeaturedAuthorDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] FeaturedAuthorFormDto dto)
    {
        var author = await authorService.CreateAsync(dto);
        return Created($"/api/featured-authors/{author.Id}", author);
    }

    /// <summary>[Admin] Edita autor em destaque (Imagem opcional).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<FeaturedAuthorDto>> Update(int id, [FromForm] FeaturedAuthorFormDto dto) =>
        Ok(await authorService.UpdateAsync(id, dto));

    /// <summary>[Admin] Exclui autor em destaque.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await authorService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>[Admin] Ativa/desativa.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPatch("{id:int}/toggle")]
    public async Task<ActionResult<FeaturedAuthorDto>> Toggle(int id) =>
        Ok(await authorService.ToggleAsync(id));
}
