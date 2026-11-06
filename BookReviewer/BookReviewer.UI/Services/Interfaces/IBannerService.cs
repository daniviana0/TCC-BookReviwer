using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Interfaces;

public interface IBannerService
{
    Task<ApiResult<List<BannerDto>>> GetAllAsync();
    Task<ApiResult<BannerDto>> GetByIdAsync(int id);
    Task<ApiResult<BannerDto>> CreateAsync(BannerFormRequestDto request);
    Task<ApiResult<BannerDto>> UpdateAsync(int id, BannerFormRequestDto request);
    Task<ApiResult> DeleteAsync(int id);
    Task<ApiResult<BannerDto>> ToggleAsync(int id);
}
