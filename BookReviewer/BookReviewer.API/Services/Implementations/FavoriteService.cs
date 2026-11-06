using BookReviewer.API.Data;
using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Models;
using BookReviewer.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookReviewer.API.Services.Implementations;

public class FavoriteService(AppDbContext db, IFileService files) : IFavoriteService
{
    public async Task<List<BookDto>> GetAllAsync(string userId)
    {
        var books = await db.Favoritos.AsNoTracking()
            .Where(f => f.UsuarioId == userId)
            .OrderByDescending(f => f.DataAdicionado)
            .Select(f => f.Livro)
            .ToBookDto(userId)
            .ToListAsync();
        return books.Prepare(files);
    }

    public async Task<FavoriteStatusDto> GetStatusAsync(string userId, int bookId)
    {
        if (!await db.Livros.AnyAsync(l => l.Id == bookId))
            throw new NotFoundException("Livro não encontrado.");

        var favorito = await db.Favoritos.AsNoTracking()
            .FirstOrDefaultAsync(f => f.UsuarioId == userId && f.LivroId == bookId);

        return new FavoriteStatusDto { LivroId = bookId, IsFavorito = favorito is not null, DataAdicionado = favorito?.DataAdicionado };
    }

    public async Task<FavoriteStatusDto> AddAsync(string userId, int bookId)
    {
        if (!await db.Livros.AnyAsync(l => l.Id == bookId))
            throw new NotFoundException("Livro não encontrado.");

        if (await db.Favoritos.AnyAsync(f => f.UsuarioId == userId && f.LivroId == bookId))
            throw new ConflictException("Este livro já está nos seus favoritos.");

        var favorito = new Favorito { UsuarioId = userId, LivroId = bookId, DataAdicionado = DateTime.UtcNow };
        db.Favoritos.Add(favorito);
        await db.SaveChangesAsync();

        return new FavoriteStatusDto { LivroId = bookId, IsFavorito = true, DataAdicionado = favorito.DataAdicionado };
    }

    public async Task RemoveAsync(string userId, int bookId)
    {
        var favorito = await db.Favoritos.FirstOrDefaultAsync(f => f.UsuarioId == userId && f.LivroId == bookId)
                       ?? throw new NotFoundException("Este livro não está nos seus favoritos.");

        db.Favoritos.Remove(favorito);
        await db.SaveChangesAsync();
    }
}
