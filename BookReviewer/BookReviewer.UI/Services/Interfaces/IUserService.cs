using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Interfaces;

public interface IUserService
{
    Task<ApiResult<List<UserAdminDto>>> GetAllAsync();
    Task<ApiResult<UserAdminDto>> GetByIdAsync(string id);
    Task<ApiResult> DeactivateAsync(string id);
}
