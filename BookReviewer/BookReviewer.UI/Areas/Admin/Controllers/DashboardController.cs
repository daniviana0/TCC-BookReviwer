using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Areas.Admin.Controllers;

public class DashboardController(IDashboardService dashboardService) : AdminBaseController
{
    // GET /Admin
    public async Task<IActionResult> Index()
    {
        var result = await dashboardService.GetAsync();
        if (IsAuthFailure(result))
            return await HandleApiErrorAsync(result, () => RedirectToAction("Index", "Home", new { area = "" }));

        return View(new AdminDashboardVM
        {
            Dados = result.Data,
            ErrorMessage = result.Success ? null : result.Message
        });
    }
}
