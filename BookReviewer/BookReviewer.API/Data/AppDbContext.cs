using BookReviewer.API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BookReviewer.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<Usuario>(options)
{
    public DbSet<Livro> Livros => Set<Livro>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Favorito> Favoritos => Set<Favorito>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<AutorDestaque> AutoresDestaque => Set<AutorDestaque>();
    public DbSet<DestaqueMes> DestaquesMes => Set<DestaqueMes>();

    /// <summary>Todas as datas são gravadas e lidas como UTC.</summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Usuario>(e =>
        {
            e.Property(u => u.Nome).IsRequired().HasMaxLength(60);
        });

        builder.Entity<Livro>(e =>
        {
            e.ToTable("Livros");
            e.Property(l => l.Titulo).IsRequired().HasMaxLength(200);
            e.Property(l => l.Autor).IsRequired().HasMaxLength(150);
            e.Property(l => l.Genero).IsRequired().HasMaxLength(60);
            e.Property(l => l.Sinopse).IsRequired().HasColumnType("text");
            e.Property(l => l.Capa).HasMaxLength(300);
            e.HasIndex(l => l.Titulo);
            e.HasIndex(l => l.Genero);
        });

        builder.Entity<Review>(e =>
        {
            e.ToTable("Reviews", t =>
            {
                t.HasCheckConstraint("CK_Reviews_Nota", "`Nota` BETWEEN 1 AND 5");
                t.HasCheckConstraint("CK_Reviews_Comentario", "CHAR_LENGTH(TRIM(`Comentario`)) >= 10");
            });
            e.Property(r => r.Comentario).IsRequired().HasMaxLength(2000);
            e.Property(r => r.Nota).IsRequired();

            // Uma review por usuário por livro
            e.HasIndex(r => new { r.UsuarioId, r.LivroId }).IsUnique();
            e.HasIndex(r => r.DataCriacao);

            e.HasOne(r => r.Usuario).WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UsuarioId).IsRequired().OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Livro).WithMany(l => l.Reviews)
                .HasForeignKey(r => r.LivroId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Favorito>(e =>
        {
            e.ToTable("Favoritos");
            // Impede favoritar o mesmo livro duas vezes
            e.HasIndex(f => new { f.UsuarioId, f.LivroId }).IsUnique();

            e.HasOne(f => f.Usuario).WithMany(u => u.Favoritos)
                .HasForeignKey(f => f.UsuarioId).IsRequired().OnDelete(DeleteBehavior.Cascade);
            e.HasOne(f => f.Livro).WithMany(l => l.Favoritos)
                .HasForeignKey(f => f.LivroId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Banner>(e =>
        {
            e.ToTable("Banners");
            e.Property(b => b.Titulo).IsRequired().HasMaxLength(120);
            e.Property(b => b.Descricao).HasMaxLength(300);
            e.Property(b => b.Imagem).IsRequired().HasMaxLength(300);
            e.Property(b => b.Link).HasMaxLength(300);
        });

        builder.Entity<AutorDestaque>(e =>
        {
            e.ToTable("AutoresDestaque");
            e.Property(a => a.Nome).IsRequired().HasMaxLength(120);
            e.Property(a => a.Descricao).HasMaxLength(500);
            e.Property(a => a.Imagem).HasMaxLength(300);
        });

        builder.Entity<DestaqueMes>(e =>
        {
            e.ToTable("DestaquesMes", t => t.HasCheckConstraint("CK_DestaquesMes_Mes", "`Mes` BETWEEN 1 AND 12"));
            // Um único destaque por mês/ano
            e.HasIndex(d => new { d.Ano, d.Mes }).IsUnique();
            e.HasOne(d => d.Livro).WithMany()
                .HasForeignKey(d => d.LivroId).IsRequired().OnDelete(DeleteBehavior.Cascade);
        });
    }
}

public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

public class NullableUtcDateTimeConverter() : ValueConverter<DateTime?, DateTime?>(
    v => v.HasValue ? (v.Value.Kind == DateTimeKind.Utc ? v.Value : v.Value.ToUniversalTime()) : v,
    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);
