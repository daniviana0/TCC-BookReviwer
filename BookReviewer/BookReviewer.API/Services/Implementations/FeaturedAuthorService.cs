using BookReviewer.API.Data;
using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Models;
using BookReviewer.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookReviewer.API.Services.Implementations;

public class FeaturedAuthorService(AppDbContext db, IFileService files) : IFeaturedAuthorService
{
    public async Task<List<FeaturedAuthorDto>> GetActiveAsync() =>
        (await db.AutoresDestaque.AsNoTracking().Where(a => a.Ativo).OrderBy(a => a.Nome).ToListAsync()).Select(Map).ToList();

    public async Task<List<FeaturedAuthorDto>> GetAllAsync() =>
        (await db.AutoresDestaque.AsNoTracking().OrderBy(a => a.Nome).ToListAsync()).Select(Map).ToList();

    public async Task<FeaturedAuthorDto> GetByIdAsync(int id) => Map(await FindAsync(id));

    public async Task<FeaturedAuthorDto> CreateAsync(FeaturedAuthorFormDto dto)
    {
        var autor = new AutorDestaque
        {
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao?.Trim(),
            Ativo = dto.Ativo,
            DataCadastro = DateTime.UtcNow
        };
        if (dto.Imagem is not null)
            autor.Imagem = await files.SaveFileAsync(dto.Imagem, ImageFolders.Autores);

        try
        {
            db.AutoresDestaque.Add(autor);
            await db.SaveChangesAsync();
        }
        catch
        {
            files.DeleteFile(autor.Imagem);
            throw;
        }

        return Map(autor);
    }

    public async Task<FeaturedAuthorDto> UpdateAsync(int id, FeaturedAuthorFormDto dto)
    {
        var autor = await FindAsync(id);
        var imagemAntiga = autor.Imagem;

        autor.Nome = dto.Nome.Trim();
        autor.Descricao = dto.Descricao?.Trim();
        autor.Ativo = dto.Ativo;
        if (dto.Imagem is not null)
            autor.Imagem = await files.SaveFileAsync(dto.Imagem, ImageFolders.Autores);

        await db.SaveChangesAsync();
        if (imagemAntiga != autor.Imagem) files.DeleteFile(imagemAntiga);

        return Map(autor);
    }

    public async Task DeleteAsync(int id)
    {
        var autor = await FindAsync(id);
        db.AutoresDestaque.Remove(autor);
        await db.SaveChangesAsync();
        files.DeleteFile(autor.Imagem);
    }

    public async Task<FeaturedAuthorDto> ToggleAsync(int id)
    {
        var autor = await FindAsync(id);
        autor.Ativo = !autor.Ativo;
        await db.SaveChangesAsync();
        return Map(autor);
    }

    private async Task<AutorDestaque> FindAsync(int id) =>
        await db.AutoresDestaque.FirstOrDefaultAsync(a => a.Id == id) ?? throw new NotFoundException("Autor em destaque não encontrado.");

    private FeaturedAuthorDto Map(AutorDestaque a) => new()
    {
        Id = a.Id,
        Nome = a.Nome,
        Descricao = a.Descricao,
        ImagemUrl = files.GetFileUrl(a.Imagem),
        Ativo = a.Ativo
    };
}
