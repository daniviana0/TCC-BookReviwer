using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;

namespace BookReviewer.UI.Services.Implementations;

public class FeaturedAuthorService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IFeaturedAuthorService
{
    public Task<ApiResult<List<FeaturedAuthorDto>>> GetAllAsync() =>
        GetAsync<List<FeaturedAuthorDto>>("featured-authors/all");

    public Task<ApiResult<FeaturedAuthorDto>> GetByIdAsync(int id) =>
        GetAsync<FeaturedAuthorDto>($"featured-authors/{id}");

    public Task<ApiResult<FeaturedAuthorDto>> CreateAsync(FeaturedAuthorFormRequestDto request) =>
        PostFormAsync<FeaturedAuthorDto>("featured-authors", ToForm(request));

    public Task<ApiResult<FeaturedAuthorDto>> UpdateAsync(int id, FeaturedAuthorFormRequestDto request) =>
        PutFormAsync<FeaturedAuthorDto>($"featured-authors/{id}", ToForm(request));

    public Task<ApiResult> DeleteAsync(int id) => base.DeleteAsync($"featured-authors/{id}");

    public Task<ApiResult<FeaturedAuthorDto>> ToggleAsync(int id) =>
        PatchAsync<FeaturedAuthorDto>($"featured-authors/{id}/toggle");

    private static MultipartFormDataContent ToForm(FeaturedAuthorFormRequestDto r) => BuildForm(
    [
        ("Nome", r.Nome),
        ("Descricao", r.Descricao),
        ("Ativo", Bool(r.Ativo))
    ], "Imagem", r.Imagem);
}
