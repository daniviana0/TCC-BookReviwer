using BookReviewer.UI.DTOs;
using BookReviewer.UI.Infrastructure;
using BookReviewer.UI.Services.Interfaces;
using BookReviewer.UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookReviewer.UI.Controllers;

public class AuthController(IAuthService authService) : AppController
{
    [HttpGet]
    public IActionResult Login(string returnUrl = null)
    {
        if (User.IsAuthenticated()) return RedirectToAction("Index", "Home");
        return View(new LoginVM { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await authService.LoginAsync(new LoginRequestDto
        {
            Email = model.Email.Trim(),
            Senha = model.Senha
        });

        if (!result.Success || string.IsNullOrEmpty(result.Data?.Token))
        {
            ModelState.AddModelError(string.Empty, result.Message ?? "Não foi possível entrar.");
            return View(model);
        }

        await authService.SignInAsync(result.Data);
        Success($"Olá, {result.Data.User?.Nome}! Que bom ver você por aqui.");
        return RedirectToLocal(model.ReturnUrl, () => RedirectToAction("Index", "Home"));
    }

    [HttpGet]
    public IActionResult Register(string returnUrl = null)
    {
        if (User.IsAuthenticated()) return RedirectToAction("Index", "Home");
        return View(new RegisterVM { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await authService.RegisterAsync(new RegisterRequestDto
        {
            Nome = model.Nome.Trim(),
            Email = model.Email.Trim(),
            Senha = model.Senha
        });

        if (!result.Success || string.IsNullOrEmpty(result.Data?.Token))
        {
            if (result.Success) ModelState.AddModelError(string.Empty, "Conta criada, mas não foi possível entrar automaticamente. Faça login.");
            else AddApiErrors(ModelState, result);
            return View(model);
        }

        await authService.SignInAsync(result.Data);
        Success("Conta criada com sucesso! Boas leituras.");
        return RedirectToLocal(model.ReturnUrl, () => RedirectToAction("Index", "Home"));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await authService.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
