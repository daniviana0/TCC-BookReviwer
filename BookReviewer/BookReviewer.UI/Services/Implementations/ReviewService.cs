using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;

namespace BookReviewer.UI.Services.Implementations;

public class ReviewService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IReviewService
{
    public Task<ApiResult<ReviewDto>> CreateAsync(int bookId, ReviewRequestDto request) =>
        PostAsync<ReviewDto>($"books/{bookId}/reviews", request);

    public Task<ApiResult<ReviewDto>> GetByIdAsync(int id) => GetAsync<ReviewDto>($"reviews/{id}");

    public Task<ApiResult<ReviewDto>> UpdateAsync(int id, ReviewRequestDto request) =>
        PutAsync<ReviewDto>($"reviews/{id}", request);

    public Task<ApiResult> DeleteAsync(int id) => base.DeleteAsync($"reviews/{id}");

    public Task<ApiResult<List<ReviewDto>>> GetMineAsync() => GetAsync<List<ReviewDto>>("reviews/me");

    public Task<ApiResult<List<ReviewDto>>> GetAllAsync(int? livroId = null, string usuarioId = null) =>
        GetAsync<List<ReviewDto>>("reviews" + Query(("livroId", livroId?.ToString()), ("usuarioId", usuarioId)));
}
