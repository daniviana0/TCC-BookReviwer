using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;

namespace BookReviewer.UI.Services.Implementations;

public class FavoriteService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IFavoriteService
{
    public Task<ApiResult<List<BookDto>>> GetAllAsync() => GetAsync<List<BookDto>>("favorites");

    public Task<ApiResult> AddAsync(int bookId) => PostAsync($"favorites/{bookId}");

    public Task<ApiResult> RemoveAsync(int bookId) => DeleteAsync($"favorites/{bookId}");
}
