using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.API.Controllers;

[ApiController]
[Route("api/banners")]
[Produces("application/json")]
public class BannersController(IBannerService bannerService) : ControllerBase
{
    /// <summary>Banners ativos (Home).</summary>
    [HttpGet]
    public async Task<ActionResult<List<BannerDto>>> GetActive() =>
        Ok(await bannerService.GetActiveAsync());

    /// <summary>[Admin] Todos os banners.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("all")]
    public async Task<ActionResult<List<BannerDto>>> GetAll() =>
        Ok(await bannerService.GetAllAsync());

    /// <summary>[Admin] Um banner.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BannerDto>> GetById(int id) =>
        Ok(await bannerService.GetByIdAsync(id));

    /// <summary>[Admin] Cria banner (multipart/form-data; Imagem obrigatória).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<BannerDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] BannerFormDto dto)
    {
        var banner = await bannerService.CreateAsync(dto);
        return Created($"/api/banners/{banner.Id}", banner);
    }

    /// <summary>[Admin] Edita banner (Imagem opcional).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<BannerDto>> Update(int id, [FromForm] BannerFormDto dto) =>
        Ok(await bannerService.UpdateAsync(id, dto));

    /// <summary>[Admin] Exclui banner.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await bannerService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>[Admin] Ativa/desativa.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPatch("{id:int}/toggle")]
    public async Task<ActionResult<BannerDto>> Toggle(int id) =>
        Ok(await bannerService.ToggleAsync(id));
}
