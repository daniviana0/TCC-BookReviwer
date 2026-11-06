using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;

namespace BookReviewer.UI.Services.Interfaces;

public interface IFeaturedBookService
{
    /// <summary>Destaque do mês atual. A API responde 404 quando ainda não foi definido.</summary>
    Task<ApiResult<FeaturedBookDto>> GetCurrentAsync();

    /// <summary>Define/altera o destaque do mês atual (escolha manual do administrador).</summary>
    Task<ApiResult<FeaturedBookDto>> SetAsync(int livroId);
}
