namespace BookReviewer.API.Models;

public class Livro
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public string Genero { get; set; }
    public string Sinopse { get; set; }

    /// <summary>Caminho relativo da capa em wwwroot (ex.: /img/livros/abc.jpg).</summary>
    public string Capa { get; set; }

    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Favorito> Favoritos { get; set; } = new List<Favorito>();
}
