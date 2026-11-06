namespace BookReviewer.API.Models;

/// <summary>Livro escolhido manualmente pelo administrador como destaque de um mês/ano.</summary>
public class DestaqueMes
{
    public int Id { get; set; }
    public int Mes { get; set; }
    public int Ano { get; set; }
    public int LivroId { get; set; }
    public DateTime DataDefinicao { get; set; } = DateTime.UtcNow;

    public Livro Livro { get; set; }
}
