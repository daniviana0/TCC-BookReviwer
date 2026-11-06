using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.API.Controllers;

[ApiController]
[Route("api/users")]
[Produces("application/json")]
[Authorize]
public class UsersController(IUserService userService) : ControllerBase
{
    /// <summary>Perfil do usuário autenticado (nome, e-mail, totais de reviews e favoritos).</summary>
    [HttpGet("me")]
    public async Task<ActionResult<ProfileDto>> Me() =>
        Ok(await userService.GetProfileAsync(User.GetUserId()));

    /// <summary>[Admin] Lista todos os usuários.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet]
    public async Task<ActionResult<List<UserAdminDto>>> GetAll() =>
        Ok(await userService.GetAllAsync());

    /// <summary>[Admin] Detalhes de um usuário.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("{id}")]
    public async Task<ActionResult<UserAdminDto>> GetById(string id) =>
        Ok(await userService.GetByIdAsync(id));

    /// <summary>[Admin] Desativa um usuário (ele não entra mais e o token atual deixa de valer).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPatch("{id}/deactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Deactivate(string id)
    {
        await userService.DeactivateAsync(id, User.GetUserId());
        return NoContent();
    }
}
