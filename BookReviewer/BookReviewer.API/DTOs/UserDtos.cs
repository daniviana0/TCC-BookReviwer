namespace BookReviewer.API.DTOs;

/// <summary>GET api/users/me ("Meu Perfil").</summary>
public class ProfileDto
{
    public string Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Perfil { get; set; }
    public int TotalReviews { get; set; }
    public int TotalFavoritos { get; set; }
}

/// <summary>Listagem administrativa de usuários.</summary>
public class UserAdminDto
{
    public string Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Perfil { get; set; }
    public bool Ativo { get; set; }
    public int TotalReviews { get; set; }
    public int TotalFavoritos { get; set; }
    public DateTime DataCadastro { get; set; }
}
