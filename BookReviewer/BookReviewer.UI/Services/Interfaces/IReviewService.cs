using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Interfaces;

public interface IReviewService
{
    Task<ApiResult<ReviewDto>> CreateAsync(int bookId, ReviewRequestDto request);
    Task<ApiResult<ReviewDto>> GetByIdAsync(int id);
    Task<ApiResult<ReviewDto>> UpdateAsync(int id, ReviewRequestDto request);
    Task<ApiResult> DeleteAsync(int id);
    Task<ApiResult<List<ReviewDto>>> GetMineAsync();

    // [Admin] moderação: todas as reviews, com filtros opcionais
    Task<ApiResult<List<ReviewDto>>> GetAllAsync(int? livroId = null, string usuarioId = null);
}
