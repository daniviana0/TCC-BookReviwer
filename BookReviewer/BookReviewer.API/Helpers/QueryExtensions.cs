using BookReviewer.API.DTOs;
using BookReviewer.API.Models;

namespace BookReviewer.API.Helpers;

/// <summary>
/// Projeções únicas para BookDto e ReviewDto: os mesmos nomes de propriedades em toda a API.
/// As imagens saem como caminho relativo e viram URL absoluta em DtoExtensions.Prepare.
/// </summary>
public static class QueryExtensions
{
    public static IQueryable<BookDto> ToBookDto(this IQueryable<Livro> query, string userId) =>
        query.Select(l => new BookDto
        {
            Id = l.Id,
            Titulo = l.Titulo,
            Autor = l.Autor,
            Genero = l.Genero,
            Sinopse = l.Sinopse,
            CapaUrl = l.Capa,
            DataCadastro = l.DataCadastro,
            MediaAvaliacoes = l.Reviews.Average(r => (double?)r.Nota) ?? 0,
            TotalReviews = l.Reviews.Count(),
            IsFavorito = userId != null && l.Favoritos.Any(f => f.UsuarioId == userId)
        });

    public static IQueryable<ReviewDto> ToReviewDto(this IQueryable<Review> query) =>
        query.Select(r => new ReviewDto
        {
            Id = r.Id,
            LivroId = r.LivroId,
            LivroTitulo = r.Livro.Titulo,
            LivroAutor = r.Livro.Autor,
            LivroCapaUrl = r.Livro.Capa,
            UsuarioId = r.UsuarioId,
            UsuarioNome = r.Usuario.Nome,
            Nota = r.Nota,
            Comentario = r.Comentario,
            DataCriacao = r.DataCriacao,
            DataAtualizacao = r.DataAtualizacao
        });
}
