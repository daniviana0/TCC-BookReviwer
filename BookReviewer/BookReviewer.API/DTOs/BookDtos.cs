using System.ComponentModel.DataAnnotations;

namespace BookReviewer.API.DTOs;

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

    /// <summary>true quando a requisição traz token e o usuário favoritou o livro.</summary>
    public bool IsFavorito { get; set; }
}

/// <summary>Cadastro/edição de livro (multipart/form-data). Na edição, uma nova Capa substitui a anterior.</summary>
public class BookFormDto
{
    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
    public string Titulo { get; set; }

    [Required(ErrorMessage = "Informe o autor.")]
    [StringLength(150, ErrorMessage = "O autor deve ter no máximo 150 caracteres.")]
    public string Autor { get; set; }

    [Required(ErrorMessage = "Informe o gênero.")]
    [StringLength(60, ErrorMessage = "O gênero deve ter no máximo 60 caracteres.")]
    public string Genero { get; set; }

    [Required(ErrorMessage = "Informe a sinopse.")]
    [StringLength(4000, MinimumLength = 10, ErrorMessage = "A sinopse deve ter entre 10 e 4000 caracteres.")]
    public string Sinopse { get; set; }

    public IFormFile Capa { get; set; }

    /// <summary>Na edição: true remove a capa atual (ignorado se uma nova capa for enviada).</summary>
    public bool RemoverCapa { get; set; }
}
