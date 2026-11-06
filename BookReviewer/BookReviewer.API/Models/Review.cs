namespace BookReviewer.API.Models;

/// <summary>Avaliação: nota (1 a 5) SEMPRE acompanhada de comentário.</summary>
public class Review
{
    public int Id { get; set; }
    public string UsuarioId { get; set; }
    public int LivroId { get; set; }
    public string Comentario { get; set; }
    public int Nota { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataAtualizacao { get; set; }

    public Usuario Usuario { get; set; }
    public Livro Livro { get; set; }
}
