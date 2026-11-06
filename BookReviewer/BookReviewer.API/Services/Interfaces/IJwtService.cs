using BookReviewer.API.Models;

namespace BookReviewer.API.Services.Interfaces;

public interface IJwtService
{
    (string Token, DateTime Expiration) GenerateToken(Usuario user, IList<string> roles);
}
