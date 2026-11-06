using BookReviewer.API.Data;
using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Models;
using BookReviewer.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookReviewer.API.Services.Implementations;

public class ReviewService(AppDbContext db, IFileService files) : IReviewService
{
    public async Task<List<ReviewDto>> GetByBookAsync(int bookId)
    {
        if (!await db.Livros.AnyAsync(l => l.Id == bookId))
            throw new NotFoundException("Livro não encontrado.");

        var reviews = await db.Reviews.AsNoTracking()
            .Where(r => r.LivroId == bookId)
            .OrderByDescending(r => r.DataCriacao)
            .ToReviewDto().ToListAsync();
        return reviews.Prepare(files);
    }

    public async Task<ReviewDto> GetByIdAsync(int id)
    {
        var review = await db.Reviews.AsNoTracking().Where(r => r.Id == id).ToReviewDto().FirstOrDefaultAsync()
                     ?? throw new NotFoundException("Avaliação não encontrada.");
        return review.Prepare(files);
    }

    public async Task<List<ReviewDto>> GetByUserAsync(string userId)
    {
        var reviews = await db.Reviews.AsNoTracking()
            .Where(r => r.UsuarioId == userId)
            .OrderByDescending(r => r.DataCriacao)
            .ToReviewDto().ToListAsync();
        return reviews.Prepare(files);
    }

    public async Task<List<ReviewDto>> GetAllAsync(int? livroId, string usuarioId)
    {
        var query = db.Reviews.AsNoTracking();
        if (livroId.HasValue) query = query.Where(r => r.LivroId == livroId.Value);
        if (!string.IsNullOrWhiteSpace(usuarioId)) query = query.Where(r => r.UsuarioId == usuarioId);

        var reviews = await query.OrderByDescending(r => r.DataCriacao).ToReviewDto().ToListAsync();
        return reviews.Prepare(files);
    }

    public async Task<ReviewDto> CreateAsync(int bookId, string userId, ReviewRequestDto dto)
    {
        var comentario = ValidateAndNormalize(dto);

        if (!await db.Livros.AnyAsync(l => l.Id == bookId))
            throw new NotFoundException("Livro não encontrado.");

        if (await db.Reviews.AnyAsync(r => r.LivroId == bookId && r.UsuarioId == userId))
            throw new ConflictException("Você já avaliou este livro. Edite sua avaliação existente.");

        var review = new Review
        {
            LivroId = bookId,
            UsuarioId = userId,          // sempre o usuário do token
            Nota = dto.Nota,
            Comentario = comentario,
            DataCriacao = DateTime.UtcNow
        };

        db.Reviews.Add(review);
        await db.SaveChangesAsync();
        return await GetByIdAsync(review.Id);
    }

    public async Task<ReviewDto> UpdateAsync(int id, string userId, ReviewRequestDto dto)
    {
        var comentario = ValidateAndNormalize(dto);

        var review = await db.Reviews.FirstOrDefaultAsync(r => r.Id == id)
                     ?? throw new NotFoundException("Avaliação não encontrada.");

        // Somente o autor edita (nem o administrador edita a review de outra pessoa)
        if (review.UsuarioId != userId)
            throw new ForbiddenException("Você só pode editar as suas próprias avaliações.");

        review.Nota = dto.Nota;
        review.Comentario = comentario;
        review.DataAtualizacao = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id, string userId, bool isAdmin)
    {
        var review = await db.Reviews.FirstOrDefaultAsync(r => r.Id == id)
                     ?? throw new NotFoundException("Avaliação não encontrada.");

        if (review.UsuarioId != userId && !isAdmin)
            throw new ForbiddenException("Você só pode excluir as suas próprias avaliações.");

        db.Reviews.Remove(review);
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Regra principal: nota (1 a 5) só é aceita com comentário válido.
    /// Repete a validação dos DataAnnotations considerando o texto sem espaços nas pontas.
    /// </summary>
    private static string ValidateAndNormalize(ReviewRequestDto dto)
    {
        var errors = new Dictionary<string, string[]>();

        if (dto.Nota is < 1 or > 5)
            errors["Nota"] = ["A nota deve ser de 1 a 5 estrelas."];

        var comentario = dto.Comentario?.Trim() ?? string.Empty;
        if (comentario.Length == 0)
            errors["Comentario"] = ["O comentário é obrigatório para registrar uma nota."];
        else if (comentario.Length < ReviewRequestDto.ComentarioMin || comentario.Length > ReviewRequestDto.ComentarioMax)
            errors["Comentario"] = [$"O comentário deve ter entre {ReviewRequestDto.ComentarioMin} e {ReviewRequestDto.ComentarioMax} caracteres."];

        if (errors.Count > 0)
            throw new BadRequestException("A avaliação precisa de uma nota de 1 a 5 e de um comentário.", errors);

        return comentario;
    }
}
