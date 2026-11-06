using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Interfaces;

public interface IHomeService
{
    Task<ApiResult<HomeDto>> GetAsync();
}
