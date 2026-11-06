namespace BookReviewer.UI.DTOs;

// GET books/{id}/reviews, GET reviews/me, GET reviews/{id}
public class ReviewDto
{
    public int Id { get; set; }
    public int LivroId { get; set; }
    public string LivroTitulo { get; set; }
    public string LivroAutor { get; set; }
    public string LivroCapaUrl { get; set; }
    public string UsuarioId { get; set; }
    public string UsuarioNome { get; set; }
    public int Nota { get; set; }
    public string Comentario { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }
}

// POST books/{id}/reviews e PUT reviews/{id}
// Regra: nota (1 a 5) e comentário são obrigatórios — não existe avaliação só com estrelas.
public class ReviewRequestDto
{
    public int Nota { get; set; }
    public string Comentario { get; set; }
}
