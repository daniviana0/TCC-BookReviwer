using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Interfaces;

public interface IAuthService
{
    Task<ApiResult<AuthResponseDto>> LoginAsync(LoginRequestDto request);
    Task<ApiResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto request);

    /// <summary>Salva o JWT na Session e cria o cookie de autenticação com as claims do usuário.</summary>
    Task SignInAsync(AuthResponseDto auth);

    /// <summary>Limpa a Session e remove o cookie de autenticação.</summary>
    Task SignOutAsync();
}
