using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace BookReviewer.UI.Infrastructure;

/// <summary>
/// Mantém cookie de autenticação e Session sincronizados: se o cookie existe mas o JWT
/// não está mais na Session (sessão expirada ou app reiniciada), encerra o login.
/// </summary>
public class SessionTokenGuardMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.IsAuthenticated() && string.IsNullOrEmpty(context.Session.GetString(SessionKeys.Token)))
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            context.User = new ClaimsPrincipal(new ClaimsIdentity());
        }

        await next(context);
    }
}
