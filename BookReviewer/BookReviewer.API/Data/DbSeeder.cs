using BookReviewer.API.Helpers;
using BookReviewer.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace BookReviewer.API.Data;

/// <summary>
/// Prepara o banco automaticamente ao iniciar a API — não é preciso rodar nenhum comando do EF:
/// 1. Cria o banco "bookreviewer" (se não existir) e todas as tabelas (se ainda não existirem).
///    Se o projeto tiver migrations (pasta Migrations), elas são usadas no lugar.
/// 2. Cria as roles Administrador e Cliente.
/// 3. Cria as contas de teste (admin e leitor) definidas em "SeedUsers" no appsettings.json.
/// 4. Cadastra livros de exemplo se a tabela estiver vazia.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<AppDbContext>();
        var config = sp.GetRequiredService<IConfiguration>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await EnsureSchemaAsync(db, logger);

        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var userManager = sp.GetRequiredService<UserManager<Usuario>>();
        await EnsureUserAsync(userManager, config.GetSection("SeedUsers:Admin"), Roles.Admin,
            "Administrador", "admin@bookreviewer.com", "Admin@123", logger);
        await EnsureUserAsync(userManager, config.GetSection("SeedUsers:Cliente"), Roles.Cliente,
            "Leitor Teste", "leitor@bookreviewer.com", "Leitor@123", logger);

        if (!await db.Livros.AnyAsync())
        {
            db.Livros.AddRange(
                new Livro { Titulo = "Dom Casmurro", Autor = "Machado de Assis", Genero = "Romance", Sinopse = "Bentinho relembra sua vida e o amor por Capitu, levantando a dúvida que atravessa gerações: houve ou não traição?" },
                new Livro { Titulo = "O Hobbit", Autor = "J.R.R. Tolkien", Genero = "Fantasia", Sinopse = "Bilbo Bolseiro deixa a tranquilidade do Condado para acompanhar anões e um mago em busca de um tesouro guardado por um dragão." },
                new Livro { Titulo = "1984", Autor = "George Orwell", Genero = "Ficção", Sinopse = "Em um Estado totalitário que vigia cada passo, Winston Smith ousa questionar o Grande Irmão." },
                new Livro { Titulo = "A Hipótese do Amor", Autor = "Ali Hazelwood", Genero = "Romance", Sinopse = "Uma doutoranda finge namorar um professor temido para convencer a melhor amiga, e a farsa sai do controle." },
                new Livro { Titulo = "Uma Família Feliz", Autor = "Raphael Montes", Genero = "Terror", Sinopse = "Por trás da aparência de família perfeita, segredos perturbadores começam a vir à tona." }
            );
            await db.SaveChangesAsync();
            logger.LogInformation("Livros de exemplo cadastrados.");
        }
    }

    private static async Task EnsureSchemaAsync(AppDbContext db, ILogger logger)
    {
        // Caso o projeto passe a usar migrations, elas têm prioridade
        if (db.Database.GetMigrations().Any())
        {
            await db.Database.MigrateAsync();
            return;
        }

        var creator = db.GetService<IRelationalDatabaseCreator>();
        if (!await creator.ExistsAsync())
        {
            await creator.CreateAsync();
            logger.LogInformation("Banco de dados criado.");
        }

        // Não usa HasTablesAsync: o banco pode ter apenas a tabela __EFMigrationsHistory
        // de uma execução anterior, o que faria a criação das tabelas ser ignorada.
        var tabelas = await db.Database
            .SqlQueryRaw<long>(
                "SELECT COUNT(*) AS `Value` FROM information_schema.tables " +
                "WHERE table_schema = DATABASE() AND LOWER(table_name) = 'aspnetusers'")
            .SingleAsync();

        if (tabelas == 0)
        {
            await creator.CreateTablesAsync();
            logger.LogInformation("Tabelas do BookReviewer criadas.");
        }
    }

    private static async Task EnsureUserAsync(UserManager<Usuario> userManager, IConfigurationSection section,
        string role, string defaultNome, string defaultEmail, string defaultSenha, ILogger logger)
    {
        var email = section["Email"] ?? defaultEmail;
        if (string.IsNullOrWhiteSpace(email) || await userManager.FindByEmailAsync(email) is not null)
            return;

        var user = new Usuario
        {
            UserName = email,
            Email = email,
            Nome = section["Nome"] ?? defaultNome,
            EmailConfirmed = true,
            Ativo = true
        };

        var result = await userManager.CreateAsync(user, section["Senha"] ?? defaultSenha);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
            logger.LogInformation("Conta de teste criada ({Role}): {Email}", role, email);
        }
        else
        {
            logger.LogWarning("Falha ao criar conta de teste {Email}: {Erros}", email,
                string.Join("; ", result.Errors.Select(e => TranslateIdentityErrors.TranslateErrorMessage(e.Code))));
        }
    }
}
