using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;

namespace BookReviewer.UI.Services.Implementations;

public class FeaturedBookService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IFeaturedBookService
{
    public Task<ApiResult<FeaturedBookDto>> GetCurrentAsync() => GetAsync<FeaturedBookDto>("featured-book");

    public Task<ApiResult<FeaturedBookDto>> SetAsync(int livroId) =>
        PutAsync<FeaturedBookDto>("featured-book", new SetFeaturedBookDto { LivroId = livroId });
}
