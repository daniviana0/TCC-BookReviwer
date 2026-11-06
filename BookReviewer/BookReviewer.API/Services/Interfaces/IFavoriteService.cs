using BookReviewer.API.DTOs;

namespace BookReviewer.API.Services.Interfaces;

public interface IFavoriteService
{
    Task<List<BookDto>> GetAllAsync(string userId);
    Task<FavoriteStatusDto> GetStatusAsync(string userId, int bookId);
    Task<FavoriteStatusDto> AddAsync(string userId, int bookId);
    Task RemoveAsync(string userId, int bookId);
}
