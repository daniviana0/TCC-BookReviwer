using BookReviewer.API.DTOs;

namespace BookReviewer.API.Services.Interfaces;

public interface IReviewService
{
    Task<List<ReviewDto>> GetByBookAsync(int bookId);
    Task<ReviewDto> GetByIdAsync(int id);
    Task<List<ReviewDto>> GetByUserAsync(string userId);
    Task<List<ReviewDto>> GetAllAsync(int? livroId, string usuarioId);
    Task<ReviewDto> CreateAsync(int bookId, string userId, ReviewRequestDto dto);
    Task<ReviewDto> UpdateAsync(int id, string userId, ReviewRequestDto dto);
    Task DeleteAsync(int id, string userId, bool isAdmin);
}
