using BookReviewer.API.DTOs;

namespace BookReviewer.API.Services.Interfaces;

public interface IFeaturedBookService
{
    /// <summary>Destaque do mês atual ou null se não definido.</summary>
    Task<FeaturedBookDto> GetCurrentAsync(string userId);
    Task<FeaturedBookDto> GetAsync(int mes, int ano, string userId);
    Task<FeaturedBookDto> SetAsync(SetFeaturedBookDto dto);
}
