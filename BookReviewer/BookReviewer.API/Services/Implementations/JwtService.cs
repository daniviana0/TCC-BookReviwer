using System.Security.Claims;
using System.Text;
using BookReviewer.API.Helpers;
using BookReviewer.API.Models;
using BookReviewer.API.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BookReviewer.API.Services.Implementations;

public class JwtService(IOptions<JwtSettings> options) : IJwtService
{
    private readonly JwtSettings _settings = options.Value;

    public (string Token, DateTime Expiration) GenerateToken(Usuario user, IList<string> roles)
    {
        var expiration = DateTime.UtcNow.AddMinutes(_settings.ExpirationInMinutes);

        var claims = new List<Claim>
        {
            new(AppClaimTypes.UserId, user.Id),
            new(AppClaimTypes.Name, user.Nome ?? string.Empty),
            new(AppClaimTypes.Email, user.Email ?? string.Empty),
            new(AppClaimTypes.TokenId, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(role => new Claim(AppClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            Expires = expiration,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), expiration);
    }
}
