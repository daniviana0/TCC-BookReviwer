using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;

namespace BookReviewer.UI.Services.Implementations;

public class DashboardService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IDashboardService
{
    public Task<ApiResult<DashboardDto>> GetAsync() => GetAsync<DashboardDto>("admin/dashboard");
}
