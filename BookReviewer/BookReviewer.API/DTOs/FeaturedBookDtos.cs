using System.ComponentModel.DataAnnotations;

namespace BookReviewer.API.DTOs;

public class FeaturedBookDto
{
    public int Mes { get; set; }
    public int Ano { get; set; }
    public DateTime DataDefinicao { get; set; }
    public BookDto Livro { get; set; }
}

/// <summary>Mes/Ano opcionais: quando omitidos, vale o mês atual.</summary>
public class SetFeaturedBookDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um livro.")]
    public int LivroId { get; set; }

    [Range(1, 12, ErrorMessage = "O mês deve estar entre 1 e 12.")]
    public int? Mes { get; set; }

    [Range(2000, 2100, ErrorMessage = "Informe um ano válido.")]
    public int? Ano { get; set; }
}
