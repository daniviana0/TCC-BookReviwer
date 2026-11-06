using System.ComponentModel.DataAnnotations;
using BookReviewer.UI.DTOs;

namespace BookReviewer.UI.ViewModels;

/// <summary>Formulário de review. Nota e comentário são obrigatórios: não existe avaliação só com estrelas.</summary>
public class ReviewFormVM
{
    public const int ComentarioMin = 10;
    public const int ComentarioMax = 2000;

    [Required]
    public int LivroId { get; set; }

    [Display(Name = "Nota")]
    [Required(ErrorMessage = "Selecione uma nota de 1 a 5 estrelas.")]
    [Range(1, 5, ErrorMessage = "Selecione uma nota de 1 a 5 estrelas.")]
    public int? Nota { get; set; }

    [Display(Name = "Comentário")]
    [Required(ErrorMessage = "Escreva um comentário para publicar sua avaliação.")]
    [StringLength(ComentarioMax, MinimumLength = ComentarioMin,
        ErrorMessage = "O comentário deve ter entre {2} e {1} caracteres.")]
    public string Comentario { get; set; }
}

public class ReviewEditVM : ReviewFormVM
{
    public int Id { get; set; }
    public string LivroTitulo { get; set; }
    public string LivroAutor { get; set; }
    public string LivroCapaUrl { get; set; }
    public string ReturnUrl { get; set; }
}

public class MyReviewsVM
{
    public List<ReviewDto> Reviews { get; set; } = new();
    public string ErrorMessage { get; set; }
}
