using BookReviewer.UI.DTOs;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Interfaces;

namespace BookReviewer.UI.Services.Implementations;

public class BannerService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    : BaseApiService(httpClient, httpContextAccessor), IBannerService
{
    public Task<ApiResult<List<BannerDto>>> GetAllAsync() => GetAsync<List<BannerDto>>("banners/all");

    public Task<ApiResult<BannerDto>> GetByIdAsync(int id) => GetAsync<BannerDto>($"banners/{id}");

    public Task<ApiResult<BannerDto>> CreateAsync(BannerFormRequestDto request) =>
        PostFormAsync<BannerDto>("banners", ToForm(request));

    public Task<ApiResult<BannerDto>> UpdateAsync(int id, BannerFormRequestDto request) =>
        PutFormAsync<BannerDto>($"banners/{id}", ToForm(request));

    public Task<ApiResult> DeleteAsync(int id) => base.DeleteAsync($"banners/{id}");

    public Task<ApiResult<BannerDto>> ToggleAsync(int id) => PatchAsync<BannerDto>($"banners/{id}/toggle");

    private static MultipartFormDataContent ToForm(BannerFormRequestDto r) => BuildForm(
    [
        ("Titulo", r.Titulo),
        ("Descricao", r.Descricao),
        ("Link", r.Link),
        ("Ativo", Bool(r.Ativo))
    ], "Imagem", r.Imagem);
}
