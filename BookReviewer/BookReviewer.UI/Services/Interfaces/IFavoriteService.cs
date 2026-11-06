using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Interfaces;

public interface IFavoriteService
{
    Task<ApiResult<List<BookDto>>> GetAllAsync();
    Task<ApiResult> AddAsync(int bookId);
    Task<ApiResult> RemoveAsync(int bookId);
}
