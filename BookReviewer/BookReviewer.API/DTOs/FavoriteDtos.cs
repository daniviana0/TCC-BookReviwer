namespace BookReviewer.API.DTOs;

public class FavoriteStatusDto
{
    public int LivroId { get; set; }
    public bool IsFavorito { get; set; }
    public DateTime? DataAdicionado { get; set; }
}
