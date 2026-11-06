using Microsoft.AspNetCore.Identity;

namespace BookReviewer.API.Models;

/// <summary>Usuário do sistema (ASP.NET Identity) com dados extras do BookReviewer.</summary>
public class Usuario : IdentityUser
{
    public string Nome { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Favorito> Favoritos { get; set; } = new List<Favorito>();
}
