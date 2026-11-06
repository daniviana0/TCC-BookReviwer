using BookReviewer.API.DTOs;

namespace BookReviewer.API.Services.Interfaces;

public interface IFeaturedAuthorService
{
    Task<List<FeaturedAuthorDto>> GetActiveAsync();
    Task<List<FeaturedAuthorDto>> GetAllAsync();
    Task<FeaturedAuthorDto> GetByIdAsync(int id);
    Task<FeaturedAuthorDto> CreateAsync(FeaturedAuthorFormDto dto);
    Task<FeaturedAuthorDto> UpdateAsync(int id, FeaturedAuthorFormDto dto);
    Task DeleteAsync(int id);
    Task<FeaturedAuthorDto> ToggleAsync(int id);
}
