using BookReviewer.API.DTOs;

namespace BookReviewer.API.Services.Interfaces;

public interface IBannerService
{
    Task<List<BannerDto>> GetActiveAsync();
    Task<List<BannerDto>> GetAllAsync();
    Task<BannerDto> GetByIdAsync(int id);
    Task<BannerDto> CreateAsync(BannerFormDto dto);
    Task<BannerDto> UpdateAsync(int id, BannerFormDto dto);
    Task DeleteAsync(int id);
    Task<BannerDto> ToggleAsync(int id);
}
