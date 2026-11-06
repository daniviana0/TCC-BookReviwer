using BookReviewer.API.Data;
using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Models;
using BookReviewer.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookReviewer.API.Services.Implementations;

public class BookService(AppDbContext db, IFileService files) : IBookService
{
    public async Task<List<BookDto>> GetAllAsync(string search, string genre, string userId)
    {
        var query = db.Livros.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(l => l.Titulo.Contains(term) || l.Autor.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            var g = genre.Trim();
            query = query.Where(l => l.Genero == g);
        }

        var books = await query.OrderBy(l => l.Titulo).ToBookDto(userId).ToListAsync();
        return books.Prepare(files);
    }

    public Task<List<string>> GetGenresAsync() =>
        db.Livros.AsNoTracking().Select(l => l.Genero).Distinct().OrderBy(g => g).ToListAsync();

    public async Task<BookDto> GetByIdAsync(int id, string userId)
    {
        var book = await db.Livros.AsNoTracking().Where(l => l.Id == id).ToBookDto(userId).FirstOrDefaultAsync()
                   ?? throw new NotFoundException("Livro não encontrado.");
        return book.Prepare(files);
    }

    public async Task<BookDto> CreateAsync(BookFormDto dto)
    {
        var livro = new Livro
        {
            Titulo = dto.Titulo.Trim(),
            Autor = dto.Autor.Trim(),
            Genero = dto.Genero.Trim(),
            Sinopse = dto.Sinopse.Trim(),
            DataCadastro = DateTime.UtcNow
        };

        if (dto.Capa is not null)
            livro.Capa = await files.SaveFileAsync(dto.Capa, ImageFolders.Livros, nameof(dto.Capa));

        try
        {
            db.Livros.Add(livro);
            await db.SaveChangesAsync();
        }
        catch
        {
            files.DeleteFile(livro.Capa);
            throw;
        }

        return await GetByIdAsync(livro.Id, null);
    }

    public async Task<BookDto> UpdateAsync(int id, BookFormDto dto)
    {
        var livro = await db.Livros.FirstOrDefaultAsync(l => l.Id == id)
                    ?? throw new NotFoundException("Livro não encontrado.");

        livro.Titulo = dto.Titulo.Trim();
        livro.Autor = dto.Autor.Trim();
        livro.Genero = dto.Genero.Trim();
        livro.Sinopse = dto.Sinopse.Trim();

        var capaAntiga = livro.Capa;
        if (dto.Capa is not null)
            livro.Capa = await files.SaveFileAsync(dto.Capa, ImageFolders.Livros, nameof(dto.Capa));
        else if (dto.RemoverCapa)
            livro.Capa = null;

        await db.SaveChangesAsync();

        if (capaAntiga != livro.Capa) files.DeleteFile(capaAntiga);

        return await GetByIdAsync(id, null);
    }

    public async Task DeleteAsync(int id)
    {
        var livro = await db.Livros.FirstOrDefaultAsync(l => l.Id == id)
                    ?? throw new NotFoundException("Livro não encontrado.");

        // Reviews, favoritos e destaques do livro são removidos em cascata (FK)
        db.Livros.Remove(livro);
        await db.SaveChangesAsync();
        files.DeleteFile(livro.Capa);
    }
}
