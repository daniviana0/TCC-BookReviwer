using BookReviewer.API.DTOs;

namespace BookReviewer.API.Services.Interfaces;

public interface IBookService
{
    Task<List<BookDto>> GetAllAsync(string search, string genre, string userId);
    Task<List<string>> GetGenresAsync();
    Task<BookDto> GetByIdAsync(int id, string userId);
    Task<BookDto> CreateAsync(BookFormDto dto);
    Task<BookDto> UpdateAsync(int id, BookFormDto dto);
    Task DeleteAsync(int id);
}
