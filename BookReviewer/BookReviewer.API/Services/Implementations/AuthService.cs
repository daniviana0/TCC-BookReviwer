using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Models;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BookReviewer.API.Services.Implementations;

public class AuthService(UserManager<Usuario> userManager, IJwtService jwtService) : IAuthService
{
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await userManager.FindByEmailAsync(email) is not null)
            throw new ConflictException("Este e-mail já está cadastrado.");

        var user = new Usuario
        {
            UserName = email,
            Email = email,
            Nome = dto.Nome.Trim(),
            Ativo = true,
            DataCadastro = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, dto.Senha);
        if (!result.Succeeded)
        {
            var messages = result.Errors
                .Select(e => TranslateIdentityErrors.TranslateErrorMessage(e.Code))
                .Distinct()
                .ToArray();
            throw new BadRequestException("Não foi possível criar a conta.",
                new Dictionary<string, string[]> { ["Senha"] = messages });
        }

        await userManager.AddToRoleAsync(user, Roles.Cliente);
        return await BuildResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email.Trim().ToLowerInvariant());

        if (user is null)
            throw new UnauthorizedException("E-mail ou senha inválidos.");

        if (await userManager.IsLockedOutAsync(user))
            throw new UnauthorizedException("Muitas tentativas inválidas. Tente novamente em alguns minutos.");

        if (!await userManager.CheckPasswordAsync(user, dto.Senha))
        {
            await userManager.AccessFailedAsync(user);
            throw new UnauthorizedException("E-mail ou senha inválidos.");
        }

        await userManager.ResetAccessFailedCountAsync(user);

        if (!user.Ativo)
            throw new ForbiddenException("Sua conta está desativada. Entre em contato com o administrador.");

        return await BuildResponseAsync(user);
    }

    public async Task<UserDto> GetCurrentAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId)
                   ?? throw new NotFoundException("Usuário não encontrado.");
        var roles = await userManager.GetRolesAsync(user);
        return ToDto(user, roles);
    }

    private async Task<AuthResponseDto> BuildResponseAsync(Usuario user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var (token, expiration) = jwtService.GenerateToken(user, roles);
        return new AuthResponseDto { Token = token, Expiration = expiration, User = ToDto(user, roles) };
    }

    private static UserDto ToDto(Usuario user, IList<string> roles) => new()
    {
        Id = user.Id,
        Nome = user.Nome,
        Email = user.Email,
        Perfil = string.Join(",", roles),
        Ativo = user.Ativo
    };
}
