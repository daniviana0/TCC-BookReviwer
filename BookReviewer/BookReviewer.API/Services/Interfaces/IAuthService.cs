using BookReviewer.API.DTOs;

namespace BookReviewer.API.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    Task<UserDto> GetCurrentAsync(string userId);
}
