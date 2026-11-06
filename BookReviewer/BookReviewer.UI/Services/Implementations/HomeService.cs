using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;

namespace BookReviewer.UI.Services.Implementations;

public class HomeService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IHomeService
{
    public Task<ApiResult<HomeDto>> GetAsync() => GetAsync<HomeDto>("home");
}
