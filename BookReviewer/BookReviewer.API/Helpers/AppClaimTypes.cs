namespace BookReviewer.API.Helpers;

/// <summary>Nomes curtos das claims gravadas no JWT (MapInboundClaims = false).</summary>
public static class AppClaimTypes
{
    public const string UserId = "sub";
    public const string Name = "name";
    public const string Email = "email";
    public const string Role = "role";
    public const string TokenId = "jti";
}
