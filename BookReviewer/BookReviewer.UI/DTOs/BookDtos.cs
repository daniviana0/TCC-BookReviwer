namespace BookReviewer.UI.DTOs;

// GET books, GET books/{id}, GET favorites
public class BookDto
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public string Genero { get; set; }
    public string Sinopse { get; set; }
    public string CapaUrl { get; set; }
    public DateTime DataCadastro { get; set; }
    public double MediaAvaliacoes { get; set; }
    public int TotalReviews { get; set; }

    /// <summary>Preenchido pela API quando a requisição possui token válido.</summary>
    public bool IsFavorito { get; set; }
}
