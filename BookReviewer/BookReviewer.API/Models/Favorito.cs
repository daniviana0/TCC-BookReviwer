namespace BookReviewer.API.Models;

public class Favorito
{
    public int Id { get; set; }
    public string UsuarioId { get; set; }
    public int LivroId { get; set; }
    public DateTime DataAdicionado { get; set; } = DateTime.UtcNow;

    public Usuario Usuario { get; set; }
    public Livro Livro { get; set; }
}
