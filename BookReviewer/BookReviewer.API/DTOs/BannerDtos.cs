using System.ComponentModel.DataAnnotations;

namespace BookReviewer.API.DTOs;

public class BannerDto
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public string ImagemUrl { get; set; }
    public string Link { get; set; }
    public bool Ativo { get; set; }
}

/// <summary>multipart/form-data. Imagem obrigatória no cadastro, opcional na edição.</summary>
public class BannerFormDto
{
    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(120, ErrorMessage = "O título deve ter no máximo 120 caracteres.")]
    public string Titulo { get; set; }

    [StringLength(300, ErrorMessage = "A descrição deve ter no máximo 300 caracteres.")]
    public string Descricao { get; set; }

    [StringLength(300, ErrorMessage = "O link deve ter no máximo 300 caracteres.")]
    public string Link { get; set; }

    public bool Ativo { get; set; } = true;

    public IFormFile Imagem { get; set; }
}
