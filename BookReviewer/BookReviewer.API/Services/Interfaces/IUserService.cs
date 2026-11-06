using BookReviewer.API.DTOs;

namespace BookReviewer.API.Services.Interfaces;

public interface IUserService
{
    Task<ProfileDto> GetProfileAsync(string userId);
    Task<List<UserAdminDto>> GetAllAsync();
    Task<UserAdminDto> GetByIdAsync(string id);
    Task DeactivateAsync(string id, string currentUserId);
}
