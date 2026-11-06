using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.API.Controllers;

[ApiController]
[Route("api/admin")]
[Produces("application/json")]
[Authorize(Roles = Roles.Admin)]
public class AdminController(IHomeService homeService) : ControllerBase
{
    /// <summary>[Admin] Totais, destaque do mês e reviews recentes.</summary>
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> Dashboard() =>
        Ok(await homeService.GetDashboardAsync());
}
