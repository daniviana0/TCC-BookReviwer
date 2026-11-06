using System.Security.Claims;
using BookReviewer.UI.DTOs;
using BookReviewer.UI.Infrastructure;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace BookReviewer.UI.Services.Implementations;

public class AuthService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IAuthService
{
    public Task<ApiResult<AuthResponseDto>> LoginAsync(LoginRequestDto request) =>
        PostAsync<AuthResponseDto>("auth/login", request, sendToken: false);

    public Task<ApiResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto request) =>
        PostAsync<AuthResponseDto>("auth/register", request, sendToken: false);

    public async Task SignInAsync(AuthResponseDto auth)
    {
        var user = auth.User;
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id ?? string.Empty),
            new(ClaimTypes.Name, user.Nome ?? string.Empty),
            new(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        var perfis = (user.Perfil ?? Roles.User)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        claims.AddRange(perfis.Select(p => new Claim(ClaimTypes.Role, p)));

        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

        var expiration = auth.Expiration.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(auth.Expiration, DateTimeKind.Utc)
            : auth.Expiration.ToUniversalTime();
        if (expiration <= DateTime.UtcNow) expiration = DateTime.UtcNow.AddMinutes(60);

        HttpContext.Session.SetString(SessionKeys.Token, auth.Token);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = false, ExpiresUtc = expiration });
    }

    public async Task SignOutAsync()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
