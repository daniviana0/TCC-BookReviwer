using System.Security.Claims;

namespace BookReviewer.UI.Infrastructure;

public static class ClaimsPrincipalExtensions
{
    public static bool IsAuthenticated(this ClaimsPrincipal user) => user?.Identity?.IsAuthenticated == true;

    public static string GetUserId(this ClaimsPrincipal user) =>
        user.IsAuthenticated() ? user.FindFirstValue(ClaimTypes.NameIdentifier) : null;

    public static string GetUserName(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

    public static string GetUserEmail(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsAuthenticated() && user.IsInRole(Roles.Admin);

    public static string GetInitials(this ClaimsPrincipal user)
    {
        var parts = user.GetUserName().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return "?";
        return parts.Length == 1
            ? parts[0][..1].ToUpperInvariant()
            : (parts[0][..1] + parts[^1][..1]).ToUpperInvariant();
    }
}
