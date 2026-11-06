using BookReviewer.API.Data;
using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Models;
using BookReviewer.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookReviewer.API.Services.Implementations;

/// <summary>Destaque do mês: escolhido manualmente pelo administrador (sem cálculo automático).</summary>
public class FeaturedBookService(AppDbContext db, IFileService files) : IFeaturedBookService
{
    public Task<FeaturedBookDto> GetCurrentAsync(string userId)
    {
        var hoje = DateTime.Now;
        return GetAsync(hoje.Month, hoje.Year, userId);
    }

    public async Task<FeaturedBookDto> GetAsync(int mes, int ano, string userId)
    {
        var destaque = await db.DestaquesMes.AsNoTracking()
            .Where(d => d.Mes == mes && d.Ano == ano)
            .Select(d => new { d.Mes, d.Ano, d.DataDefinicao, d.LivroId })
            .FirstOrDefaultAsync();

        if (destaque is null) return null;

        var livro = await db.Livros.AsNoTracking()
            .Where(l => l.Id == destaque.LivroId)
            .ToBookDto(userId)
            .FirstOrDefaultAsync();

        return new FeaturedBookDto
        {
            Mes = destaque.Mes,
            Ano = destaque.Ano,
            DataDefinicao = destaque.DataDefinicao,
            Livro = livro.Prepare(files)
        };
    }

    public async Task<FeaturedBookDto> SetAsync(SetFeaturedBookDto dto)
    {
        if (!await db.Livros.AnyAsync(l => l.Id == dto.LivroId))
            throw new NotFoundException("Livro não encontrado.");

        var hoje = DateTime.Now;
        var mes = dto.Mes ?? hoje.Month;
        var ano = dto.Ano ?? hoje.Year;

        var destaque = await db.DestaquesMes.FirstOrDefaultAsync(d => d.Mes == mes && d.Ano == ano);
        if (destaque is null)
        {
            destaque = new DestaqueMes { Mes = mes, Ano = ano };
            db.DestaquesMes.Add(destaque);
        }

        destaque.LivroId = dto.LivroId;
        destaque.DataDefinicao = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return await GetAsync(mes, ano, null);
    }
}
