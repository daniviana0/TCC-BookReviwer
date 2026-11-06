using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Interfaces;

public interface IFeaturedAuthorService
{
    Task<ApiResult<List<FeaturedAuthorDto>>> GetAllAsync();
    Task<ApiResult<FeaturedAuthorDto>> GetByIdAsync(int id);
    Task<ApiResult<FeaturedAuthorDto>> CreateAsync(FeaturedAuthorFormRequestDto request);
    Task<ApiResult<FeaturedAuthorDto>> UpdateAsync(int id, FeaturedAuthorFormRequestDto request);
    Task<ApiResult> DeleteAsync(int id);
    Task<ApiResult<FeaturedAuthorDto>> ToggleAsync(int id);
}
