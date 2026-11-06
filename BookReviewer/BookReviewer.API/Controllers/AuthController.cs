using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.API.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController(IAuthService authService) : ControllerBase
{
    /// <summary>Cria uma conta (perfil Cliente) e já retorna o token.</summary>
    [HttpPost("register")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequestDto dto)
    {
        var result = await authService.RegisterAsync(dto);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Autentica com e-mail e senha e retorna o JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginRequestDto dto) =>
        Ok(await authService.LoginAsync(dto));

    /// <summary>Dados do usuário autenticado.</summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me() =>
        Ok(await authService.GetCurrentAsync(User.GetUserId()));

    /// <summary>Valida o token enviado (401 se inválido ou expirado).</summary>
    [Authorize]
    [HttpGet("validate")]
    public async Task<ActionResult<TokenValidationResponseDto>> Validate() =>
        Ok(new TokenValidationResponseDto { Valido = true, User = await authService.GetCurrentAsync(User.GetUserId()) });
}
