using BookReviewer.API.DTOs;

namespace BookReviewer.API.Services.Interfaces;

public interface IHomeService
{
    Task<HomeDto> GetHomeAsync(string userId);
    Task<DashboardDto> GetDashboardAsync();
}
