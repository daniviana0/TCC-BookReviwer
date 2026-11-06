using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Interfaces;

public interface IBookService
{
    Task<ApiResult<List<BookDto>>> GetAllAsync(string search = null, string genre = null);
    Task<ApiResult<List<string>>> GetGenresAsync();
    Task<ApiResult<BookDto>> GetByIdAsync(int id);
    Task<ApiResult<List<ReviewDto>>> GetReviewsAsync(int bookId);

    // [Admin]
    Task<ApiResult<BookDto>> CreateAsync(BookFormRequestDto request);
    Task<ApiResult<BookDto>> UpdateAsync(int id, BookFormRequestDto request);
    Task<ApiResult> DeleteAsync(int id);
}
