using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;

namespace BookReviewer.UI.Services.Implementations;

public class UserService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IUserService
{
    public Task<ApiResult<List<UserAdminDto>>> GetAllAsync() => GetAsync<List<UserAdminDto>>("users");

    public Task<ApiResult<UserAdminDto>> GetByIdAsync(string id) =>
        GetAsync<UserAdminDto>($"users/{Uri.EscapeDataString(id)}");

    public Task<ApiResult> DeactivateAsync(string id) =>
        PatchAsync($"users/{Uri.EscapeDataString(id)}/deactivate");
}
