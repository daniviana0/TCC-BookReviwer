using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.API.Controllers;

[ApiController]
[Route("api/books")]
[Produces("application/json")]
public class BooksController(IBookService bookService, IReviewService reviewService) : ControllerBase
{
    /// <summary>Lista livros. Filtros opcionais: search (título ou autor) e genre.</summary>
    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> GetAll([FromQuery] string search, [FromQuery] string genre) =>
        Ok(await bookService.GetAllAsync(search, genre, User.GetUserId()));

    /// <summary>Gêneros existentes (para filtros).</summary>
    [HttpGet("genres")]
    public async Task<ActionResult<List<string>>> GetGenres() =>
        Ok(await bookService.GetGenresAsync());

    /// <summary>Detalhes do livro com média e total de reviews.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDto>> GetById(int id) =>
        Ok(await bookService.GetByIdAsync(id, User.GetUserId()));

    /// <summary>Reviews do livro.</summary>
    [HttpGet("{id:int}/reviews")]
    public async Task<ActionResult<List<ReviewDto>>> GetReviews(int id) =>
        Ok(await reviewService.GetByBookAsync(id));

    /// <summary>Publica a review do usuário autenticado (nota 1 a 5 + comentário obrigatórios).</summary>
    [Authorize]
    [HttpPost("{id:int}/reviews")]
    [ProducesResponseType<ReviewDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateReview(int id, ReviewRequestDto dto)
    {
        var review = await reviewService.CreateAsync(id, User.GetUserId(), dto);
        return Created($"/api/reviews/{review.Id}", review);
    }

    /// <summary>[Admin] Cadastra livro (multipart/form-data; Capa opcional).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<BookDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] BookFormDto dto)
    {
        var book = await bookService.CreateAsync(dto);
        return Created($"/api/books/{book.Id}", book);
    }

    /// <summary>[Admin] Atualiza livro (multipart/form-data; nova Capa substitui a anterior).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<BookDto>> Update(int id, [FromForm] BookFormDto dto) =>
        Ok(await bookService.UpdateAsync(id, dto));

    /// <summary>[Admin] Exclui livro (reviews, favoritos e destaques relacionados também são removidos).</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await bookService.DeleteAsync(id);
        return NoContent();
    }
}
