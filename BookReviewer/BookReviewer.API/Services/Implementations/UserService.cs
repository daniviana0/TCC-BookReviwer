using BookReviewer.API.Data;
using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookReviewer.API.Services.Implementations;

public class UserService(AppDbContext db) : IUserService
{
    public async Task<ProfileDto> GetProfileAsync(string userId)
    {
        var profile = await db.Users
            .Where(u => u.Id == userId)
            .Select(u => new ProfileDto
            {
                Id = u.Id,
                Nome = u.Nome,
                Email = u.Email,
                TotalReviews = u.Reviews.Count(),
                TotalFavoritos = u.Favoritos.Count()
            })
            .FirstOrDefaultAsync() ?? throw new NotFoundException("Usuário não encontrado.");

        profile.Perfil = string.Join(",", await GetRolesAsync(userId));
        return profile;
    }

    public async Task<List<UserAdminDto>> GetAllAsync()
    {
        var users = await Query().OrderBy(u => u.Nome).ToListAsync();
        var roles = await RoleLookupAsync();
        users.ForEach(u => u.Perfil = string.Join(",", roles[u.Id]));
        return users;
    }

    public async Task<UserAdminDto> GetByIdAsync(string id)
    {
        var user = await Query().FirstOrDefaultAsync(u => u.Id == id)
                   ?? throw new NotFoundException("Usuário não encontrado.");
        user.Perfil = string.Join(",", await GetRolesAsync(id));
        return user;
    }

    public async Task DeactivateAsync(string id, string currentUserId)
    {
        if (id == currentUserId)
            throw new BadRequestException("Você não pode desativar a sua própria conta.");

        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id)
                   ?? throw new NotFoundException("Usuário não encontrado.");

        if ((await GetRolesAsync(id)).Contains(Roles.Admin))
            throw new ForbiddenException("Não é possível desativar um administrador.");

        if (!user.Ativo) return;

        user.Ativo = false;
        await db.SaveChangesAsync();
    }

    private IQueryable<UserAdminDto> Query() =>
        db.Users.Select(u => new UserAdminDto
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            Ativo = u.Ativo,
            TotalReviews = u.Reviews.Count(),
            TotalFavoritos = u.Favoritos.Count(),
            DataCadastro = u.DataCadastro
        });

    private async Task<List<string>> GetRolesAsync(string userId) =>
        await (from ur in db.UserRoles
               join r in db.Roles on ur.RoleId equals r.Id
               where ur.UserId == userId
               select r.Name).ToListAsync();

    private async Task<ILookup<string, string>> RoleLookupAsync()
    {
        var pairs = await (from ur in db.UserRoles
                           join r in db.Roles on ur.RoleId equals r.Id
                           select new { ur.UserId, r.Name }).ToListAsync();
        return pairs.ToLookup(p => p.UserId, p => p.Name);
    }
}
