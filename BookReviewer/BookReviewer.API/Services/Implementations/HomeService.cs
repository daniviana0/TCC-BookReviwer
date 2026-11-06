using BookReviewer.API.Data;
using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookReviewer.API.Services.Implementations;

/// <summary>Agrega dados para a Home pública e para a dashboard administrativa.</summary>
public class HomeService(
    AppDbContext db,
    IFileService files,
    IBannerService banners,
    IFeaturedAuthorService authors,
    IFeaturedBookService featuredBook) : IHomeService
{
    private const int LivrosNaHome = 8;
    private const int ReviewsNaHome = 3;
    private const int ReviewsNaDashboard = 5;

    public async Task<HomeDto> GetHomeAsync(string userId)
    {
        var home = new HomeDto
        {
            Banners = await banners.GetActiveAsync(),
            Estatisticas = new HomeStatsDto
            {
                TotalReviews = await db.Reviews.CountAsync(),
                TotalLivros = await db.Livros.CountAsync(),
                TotalUsuarios = await db.Users.CountAsync(u => u.Ativo),
                TotalGeneros = await db.Livros.Select(l => l.Genero).Distinct().CountAsync()
            },
            DestaqueDoMes = (await featuredBook.GetCurrentAsync(userId))?.Livro,
            AutoresDestaque = await authors.GetActiveAsync()
        };

        home.Livros = (await db.Livros.AsNoTracking()
            .OrderBy(l => l.Titulo)
            .ToBookDto(userId)
            .Take(LivrosNaHome)
            .ToListAsync()).Prepare(files);

        home.UltimasReviews = (await db.Reviews.AsNoTracking()
            .OrderByDescending(r => r.DataCriacao)
            .ToReviewDto()
            .Take(ReviewsNaHome)
            .ToListAsync()).Prepare(files);

        return home;
    }

    public async Task<DashboardDto> GetDashboardAsync() => new()
    {
        TotalUsuarios = await db.Users.CountAsync(),
        TotalLivros = await db.Livros.CountAsync(),
        TotalReviews = await db.Reviews.CountAsync(),
        TotalFavoritos = await db.Favoritos.CountAsync(),
        DestaqueDoMes = await featuredBook.GetCurrentAsync(null),
        ReviewsRecentes = (await db.Reviews.AsNoTracking()
            .OrderByDescending(r => r.DataCriacao)
            .ToReviewDto()
            .Take(ReviewsNaDashboard)
            .ToListAsync()).Prepare(files)
    };
}
