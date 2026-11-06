using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;

namespace BookReviewer.UI.Services.Implementations;

public class ProfileService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IProfileService
{
    public Task<ApiResult<ProfileDto>> GetMeAsync() => GetAsync<ProfileDto>("users/me");
}
