using BookReviewer.API.DTOs;
using BookReviewer.API.Services.Interfaces;

namespace BookReviewer.API.Helpers;

/// <summary>Finaliza DTOs projetados: converte caminhos de imagem em URLs absolutas e arredonda a média.</summary>
public static class DtoExtensions
{
    public static BookDto Prepare(this BookDto book, IFileService files)
    {
        if (book is null) return null;
        book.CapaUrl = files.GetFileUrl(book.CapaUrl);
        book.MediaAvaliacoes = Math.Round(book.MediaAvaliacoes, 1);
        return book;
    }

    public static List<BookDto> Prepare(this List<BookDto> books, IFileService files)
    {
        books.ForEach(b => b.Prepare(files));
        return books;
    }

    public static ReviewDto Prepare(this ReviewDto review, IFileService files)
    {
        if (review is null) return null;
        review.LivroCapaUrl = files.GetFileUrl(review.LivroCapaUrl);
        return review;
    }

    public static List<ReviewDto> Prepare(this List<ReviewDto> reviews, IFileService files)
    {
        reviews.ForEach(r => r.Prepare(files));
        return reviews;
    }
}
