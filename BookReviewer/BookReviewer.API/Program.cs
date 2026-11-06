using System.Text;
using BookReviewer.API.Data;
using BookReviewer.API.DTOs;
using BookReviewer.API.Helpers;
using BookReviewer.API.Middleware;
using BookReviewer.API.Models;
using BookReviewer.API.Services.Implementations;
using BookReviewer.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ---------------- Banco de dados (MySQL/MariaDB do XAMPP) ----------------
var connectionString = config.GetConnectionString("Conexao")
    ?? throw new InvalidOperationException("ConnectionStrings:Conexao não configurada no appsettings.json.");

// Detecta a versão do servidor sem depender de o banco "bookreviewer" já existir
var serverConnection = new MySqlConnectionStringBuilder(connectionString) { Database = string.Empty }.ConnectionString;
ServerVersion serverVersion;
try
{
    serverVersion = ServerVersion.AutoDetect(serverConnection);
}
catch (MySqlException ex)
{
    throw new InvalidOperationException(
        "Não foi possível conectar ao MySQL. Abra o painel do XAMPP, clique em Start no MySQL " +
        "e confira usuário/senha em ConnectionStrings:Conexao (appsettings.json).", ex);
}

builder.Services.AddDbContext<AppDbContext>(options => options.UseMySql(connectionString, serverVersion));

// ---------------- Identity (usuários, senhas e roles) ----------------
builder.Services
    .AddIdentityCore<Usuario>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredUniqueChars = 0;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

// ---------------- JWT ----------------
builder.Services.Configure<JwtSettings>(config.GetSection(JwtSettings.SectionName));
var jwt = config.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
    ?? throw new InvalidOperationException("Seção JwtSettings não configurada.");
if (string.IsNullOrWhiteSpace(jwt.SecretKey) || Encoding.UTF8.GetByteCount(jwt.SecretKey) < 32)
    throw new InvalidOperationException("JwtSettings:SecretKey deve ter pelo menos 32 caracteres.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = AppClaimTypes.Name,
            RoleClaimType = AppClaimTypes.Role
        };

        options.Events = new JwtBearerEvents
        {
            // Usuário desativado perde o acesso na hora, mesmo com token ainda válido
            OnTokenValidated = async context =>
            {
                var userId = context.Principal?.FindFirst(AppClaimTypes.UserId)?.Value;
                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                if (userId is null || !await db.Users.AsNoTracking().AnyAsync(u => u.Id == userId && u.Ativo))
                    context.Fail("Usuário inexistente ou desativado.");
            },
            OnChallenge = async context =>
            {
                context.HandleResponse();
                await ApiJson.WriteErrorAsync(context.Response, StatusCodes.Status401Unauthorized,
                    "Você precisa estar autenticado para acessar este recurso.");
            },
            OnForbidden = context => ApiJson.WriteErrorAsync(context.Response, StatusCodes.Status403Forbidden,
                "Você não tem permissão para acessar este recurso.")
        };
    });

builder.Services.AddAuthorization();

// ---------------- Controllers + formato padrão de erro de validação ----------------
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value != null && e.Value.Errors.Count > 0)
            .GroupBy(e => NormalizeField(e.Key))
            .ToDictionary(
                g => g.Key,
                g => g.SelectMany(e => e.Value.Errors)
                      .Select(err => err.Exception is not null || string.IsNullOrWhiteSpace(err.ErrorMessage)
                          ? "Valor inválido."
                          : err.ErrorMessage)
                      .Distinct()
                      .ToArray());

        return new BadRequestObjectResult(new ErrorResponse
        {
            StatusCode = StatusCodes.Status400BadRequest,
            Message = "Um ou mais campos são inválidos.",
            Errors = errors
        });
    };
});

// ---------------- Services ----------------
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IFavoriteService, FavoriteService>();
builder.Services.AddScoped<IBannerService, BannerService>();
builder.Services.AddScoped<IFeaturedAuthorService, FeaturedAuthorService>();
builder.Services.AddScoped<IFeaturedBookService, FeaturedBookService>();
builder.Services.AddScoped<IHomeService, HomeService>();

// ---------------- CORS (BookReviewer.UI em desenvolvimento) ----------------
const string CorsPolicy = "BookReviewerUI";
var allowedOrigins = config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddPolicy(CorsPolicy, policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

// ---------------- Swagger com Bearer ----------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "BookReviewer.API", Version = "v1" });
    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cole apenas o token retornado por /api/auth/login (sem a palavra Bearer)."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });
});

var app = builder.Build();

// ---------------- Banco + contas de teste (automático) ----------------
await DbSeeder.SeedAsync(app.Services);

// ---------------- Pipeline ----------------
app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "BookReviewer.API v1"));
}

app.UseStaticFiles();          // imagens enviadas (wwwroot/img/...)
app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

// "$.nota" / "dto.Nota" → "Nota" (mesmo nome usado pelos ViewModels da UI)
static string NormalizeField(string key)
{
    var name = key.Split('.', StringSplitOptions.RemoveEmptyEntries).LastOrDefault()?.TrimStart('$') ?? string.Empty;
    return name.Length == 0 ? string.Empty : char.ToUpperInvariant(name[0]) + name[1..];
}
