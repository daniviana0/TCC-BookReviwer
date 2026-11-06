namespace BookReviewer.API.Models;

public class AutorDestaque
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }

    /// <summary>Caminho relativo da imagem em wwwroot.</summary>
    public string Imagem { get; set; }

    public bool Ativo { get; set; } = true;
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
}
