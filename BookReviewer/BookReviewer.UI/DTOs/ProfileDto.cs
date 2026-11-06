namespace BookReviewer.UI.DTOs;

// GET users/me
public class ProfileDto
{
    public string Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Perfil { get; set; }
    public int TotalReviews { get; set; }
    public int TotalFavoritos { get; set; }
}
