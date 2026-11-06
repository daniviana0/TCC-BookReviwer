using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.API.Controllers;

[ApiController]
[Route("api/reviews")]
[Produces("application/json")]
public class ReviewsController(IReviewService reviewService) : ControllerBase
{
    /// <summary>[Admin] Todas as reviews (moderação). Filtros opcionais: livroId, usuarioId.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet]
    public async Task<ActionResult<List<ReviewDto>>> GetAll([FromQuery] int? livroId, [FromQuery] string usuarioId) =>
        Ok(await reviewService.GetAllAsync(livroId, usuarioId));

    /// <summary>Reviews do usuário autenticado ("Minhas Reviews").</summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<List<ReviewDto>>> GetMine() =>
        Ok(await reviewService.GetByUserAsync(User.GetUserId()));

    /// <summary>Uma review específica.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReviewDto>> GetById(int id) =>
        Ok(await reviewService.GetByIdAsync(id));

    /// <summary>Edita a própria review (403 se não for o autor).</summary>
    [Authorize]
    [HttpPut("{id:int}")]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ReviewDto>> Update(int id, ReviewRequestDto dto) =>
        Ok(await reviewService.UpdateAsync(id, User.GetUserId(), dto));

    /// <summary>Exclui a própria review; o administrador pode excluir qualquer uma.</summary>
    [Authorize]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(int id)
    {
        await reviewService.DeleteAsync(id, User.GetUserId(), User.IsAdmin());
        return NoContent();
    }
}
