namespace BookReviewer.API.Models;

public class Banner
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }

    /// <summary>Caminho relativo da imagem em wwwroot.</summary>
    public string Imagem { get; set; }

    /// <summary>Link opcional (ex.: /Books?genero=Romance).</summary>
    public string Link { get; set; }

    public bool Ativo { get; set; } = true;
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
}
