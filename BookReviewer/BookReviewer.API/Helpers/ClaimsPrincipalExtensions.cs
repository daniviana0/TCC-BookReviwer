using System.Security.Claims;

namespace BookReviewer.API.Helpers;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Id do usuário autenticado, lido do JWT (nunca do corpo da requisição).</summary>
    public static string GetUserId(this ClaimsPrincipal user) =>
        user?.Identity?.IsAuthenticated == true ? user.FindFirstValue(AppClaimTypes.UserId) : null;

    public static bool IsAdmin(this ClaimsPrincipal user) => user?.IsInRole(Roles.Admin) == true;
}
