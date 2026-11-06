using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Controllers;

[Authorize]
public class ProfileController(IProfileService profileService, IReviewService reviewService) : AppController
{
    // GET /Profile
    public async Task<IActionResult> Index()
    {
        var profile = await profileService.GetMeAsync();
        if (profile.IsUnauthorized)
            return await HandleApiErrorAsync(profile, () => RedirectToAction("Index", "Home"));

        var vm = new ProfileVM
        {
            Perfil = profile.Data,
            ErrorMessage = profile.Success ? null : profile.Message
        };

        var reviews = await reviewService.GetMineAsync();
        if (reviews.Success)
            vm.ReviewsRecentes = (reviews.Data ?? new()).Take(3).ToList();

        return View(vm);
    }
}
