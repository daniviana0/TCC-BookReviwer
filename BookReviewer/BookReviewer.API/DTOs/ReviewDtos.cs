using System.ComponentModel.DataAnnotations;

namespace BookReviewer.API.DTOs;

public class ReviewDto
{
    public int Id { get; set; }
    public int LivroId { get; set; }
    public string LivroTitulo { get; set; }
    public string LivroAutor { get; set; }
    public string LivroCapaUrl { get; set; }
    public string UsuarioId { get; set; }
    public string UsuarioNome { get; set; }
    public int Nota { get; set; }
    public string Comentario { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }
}

/// <summary>
/// Criação e edição de review. Nota e comentário são obrigatórios (não existe avaliação só com estrelas).
/// O autor NUNCA vem do corpo: é sempre o usuário do token.
/// </summary>
public class ReviewRequestDto
{
    public const int ComentarioMin = 10;
    public const int ComentarioMax = 2000;

    [Range(1, 5, ErrorMessage = "A nota deve ser de 1 a 5 estrelas.")]
    public int Nota { get; set; }

    [Required(ErrorMessage = "O comentário é obrigatório para registrar uma nota.")]
    [StringLength(ComentarioMax, MinimumLength = ComentarioMin,
        ErrorMessage = "O comentário deve ter entre {2} e {1} caracteres.")]
    public string Comentario { get; set; }
}
