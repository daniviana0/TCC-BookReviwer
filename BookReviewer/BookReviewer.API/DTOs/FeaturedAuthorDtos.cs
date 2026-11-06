using System.ComponentModel.DataAnnotations;

namespace BookReviewer.API.DTOs;

public class FeaturedAuthorDto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public string ImagemUrl { get; set; }
    public bool Ativo { get; set; }
}

/// <summary>multipart/form-data. Imagem opcional.</summary>
public class FeaturedAuthorFormDto
{
    [Required(ErrorMessage = "Informe o nome do autor.")]
    [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres.")]
    public string Nome { get; set; }

    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    public string Descricao { get; set; }

    public bool Ativo { get; set; } = true;

    public IFormFile Imagem { get; set; }
}
