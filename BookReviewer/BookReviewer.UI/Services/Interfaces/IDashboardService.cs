using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Interfaces;

public interface IDashboardService
{
    Task<ApiResult<DashboardDto>> GetAsync();
}
