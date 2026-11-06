using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;

namespace BookReviewer.UI.Services.Implementations;

public class BookService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IBookService
{
    public Task<ApiResult<List<BookDto>>> GetAllAsync(string search = null, string genre = null) =>
        GetAsync<List<BookDto>>("books" + Query(("search", search), ("genre", genre)));

    public Task<ApiResult<List<string>>> GetGenresAsync() => GetAsync<List<string>>("books/genres");

    public Task<ApiResult<BookDto>> GetByIdAsync(int id) => GetAsync<BookDto>($"books/{id}");

    public Task<ApiResult<List<ReviewDto>>> GetReviewsAsync(int bookId) =>
        GetAsync<List<ReviewDto>>($"books/{bookId}/reviews");

    public Task<ApiResult<BookDto>> CreateAsync(BookFormRequestDto request) =>
        PostFormAsync<BookDto>("books", ToForm(request));

    public Task<ApiResult<BookDto>> UpdateAsync(int id, BookFormRequestDto request) =>
        PutFormAsync<BookDto>($"books/{id}", ToForm(request));

    public Task<ApiResult> DeleteAsync(int id) => base.DeleteAsync($"books/{id}");

    private static MultipartFormDataContent ToForm(BookFormRequestDto r) => BuildForm(
    [
        ("Titulo", r.Titulo),
        ("Autor", r.Autor),
        ("Genero", r.Genero),
        ("Sinopse", r.Sinopse),
        ("RemoverCapa", Bool(r.RemoverCapa))
    ], "Capa", r.Capa);
}
