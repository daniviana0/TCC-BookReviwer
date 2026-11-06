using BookReviewer.API.Data;
using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Models;
using BookReviewer.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookReviewer.API.Services.Implementations;

public class BannerService(AppDbContext db, IFileService files) : IBannerService
{
    public async Task<List<BannerDto>> GetActiveAsync() =>
        (await db.Banners.AsNoTracking().Where(b => b.Ativo).OrderBy(b => b.Id).ToListAsync()).Select(Map).ToList();

    public async Task<List<BannerDto>> GetAllAsync() =>
        (await db.Banners.AsNoTracking().OrderBy(b => b.Id).ToListAsync()).Select(Map).ToList();

    public async Task<BannerDto> GetByIdAsync(int id) => Map(await FindAsync(id));

    public async Task<BannerDto> CreateAsync(BannerFormDto dto)
    {
        if (dto.Imagem is null)
            throw new BadRequestException("A imagem do banner é obrigatória.",
                new Dictionary<string, string[]> { ["Imagem"] = ["A imagem do banner é obrigatória."] });

        var banner = new Banner
        {
            Titulo = dto.Titulo.Trim(),
            Descricao = dto.Descricao?.Trim(),
            Link = dto.Link?.Trim(),
            Ativo = dto.Ativo,
            DataCadastro = DateTime.UtcNow,
            Imagem = await files.SaveFileAsync(dto.Imagem, ImageFolders.Banners)
        };

        try
        {
            db.Banners.Add(banner);
            await db.SaveChangesAsync();
        }
        catch
        {
            files.DeleteFile(banner.Imagem);
            throw;
        }

        return Map(banner);
    }

    public async Task<BannerDto> UpdateAsync(int id, BannerFormDto dto)
    {
        var banner = await FindAsync(id);
        var imagemAntiga = banner.Imagem;

        banner.Titulo = dto.Titulo.Trim();
        banner.Descricao = dto.Descricao?.Trim();
        banner.Link = dto.Link?.Trim();
        banner.Ativo = dto.Ativo;
        if (dto.Imagem is not null)
            banner.Imagem = await files.SaveFileAsync(dto.Imagem, ImageFolders.Banners);

        await db.SaveChangesAsync();
        if (imagemAntiga != banner.Imagem) files.DeleteFile(imagemAntiga);

        return Map(banner);
    }

    public async Task DeleteAsync(int id)
    {
        var banner = await FindAsync(id);
        db.Banners.Remove(banner);
        await db.SaveChangesAsync();
        files.DeleteFile(banner.Imagem);
    }

    public async Task<BannerDto> ToggleAsync(int id)
    {
        var banner = await FindAsync(id);
        banner.Ativo = !banner.Ativo;
        await db.SaveChangesAsync();
        return Map(banner);
    }

    private async Task<Banner> FindAsync(int id) =>
        await db.Banners.FirstOrDefaultAsync(b => b.Id == id) ?? throw new NotFoundException("Banner não encontrado.");

    private BannerDto Map(Banner b) => new()
    {
        Id = b.Id,
        Titulo = b.Titulo,
        Descricao = b.Descricao,
        ImagemUrl = files.GetFileUrl(b.Imagem),
        Link = b.Link,
        Ativo = b.Ativo
    };
}
