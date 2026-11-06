using System.ComponentModel.DataAnnotations;
using BookReviewer.UI.DTOs;

namespace BookReviewer.UI.ViewModels.Admin;

// ---------- Dashboard ----------
public class AdminDashboardVM
{
    public DashboardDto Dados { get; set; }
    public string ErrorMessage { get; set; }
}

// ---------- Livros ----------
public class AdminBooksIndexVM
{
    public List<BookDto> Livros { get; set; } = new();
    public string Busca { get; set; }
    public string ErrorMessage { get; set; }
}

public class AdminBookDetailsVM
{
    public BookDto Livro { get; set; }
    public List<ReviewDto> Reviews { get; set; } = new();
}

public class AdminBookFormVM
{
    public int? Id { get; set; }

    [Display(Name = "Título")]
    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
    public string Titulo { get; set; }

    [Display(Name = "Autor")]
    [Required(ErrorMessage = "Informe o autor.")]
    [StringLength(150, ErrorMessage = "O autor deve ter no máximo 150 caracteres.")]
    public string Autor { get; set; }

    [Display(Name = "Gênero")]
    [Required(ErrorMessage = "Informe o gênero.")]
    [StringLength(60, ErrorMessage = "O gênero deve ter no máximo 60 caracteres.")]
    public string Genero { get; set; }

    [Display(Name = "Sinopse")]
    [Required(ErrorMessage = "Informe a sinopse.")]
    [StringLength(4000, MinimumLength = 10, ErrorMessage = "A sinopse deve ter entre {2} e {1} caracteres.")]
    public string Sinopse { get; set; }

    [Display(Name = "Capa")]
    public IFormFile Capa { get; set; }

    [Display(Name = "Remover capa atual")]
    public bool RemoverCapa { get; set; }

    public string CapaAtualUrl { get; set; }
    public List<string> GenerosExistentes { get; set; } = new();

    public bool IsEdit => Id.HasValue;
}

// ---------- Reviews ----------
public class AdminReviewsIndexVM
{
    public List<ReviewDto> Reviews { get; set; } = new();
    public List<BookDto> Livros { get; set; } = new();
    public int? LivroId { get; set; }
    public string ErrorMessage { get; set; }
}

// ---------- Usuários ----------
public class AdminUsersIndexVM
{
    public List<UserAdminDto> Usuarios { get; set; } = new();
    public string Busca { get; set; }
    public string ErrorMessage { get; set; }
}

public class AdminUserDetailsVM
{
    public UserAdminDto Usuario { get; set; }
    public List<ReviewDto> Reviews { get; set; } = new();
    public string ReviewsErrorMessage { get; set; }
}

// ---------- Banners ----------
public class AdminBannersIndexVM
{
    public List<BannerDto> Banners { get; set; } = new();
    public string ErrorMessage { get; set; }
}

public class AdminBannerFormVM
{
    public int? Id { get; set; }

    [Display(Name = "Título")]
    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(120, ErrorMessage = "O título deve ter no máximo 120 caracteres.")]
    public string Titulo { get; set; }

    [Display(Name = "Descrição")]
    [StringLength(300, ErrorMessage = "A descrição deve ter no máximo 300 caracteres.")]
    public string Descricao { get; set; }

    [Display(Name = "Link (opcional)")]
    [StringLength(300, ErrorMessage = "O link deve ter no máximo 300 caracteres.")]
    public string Link { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;

    [Display(Name = "Imagem")]
    public IFormFile Imagem { get; set; }

    public string ImagemAtualUrl { get; set; }

    public bool IsEdit => Id.HasValue;
}

// ---------- Autores em destaque ----------
public class AdminAuthorsIndexVM
{
    public List<FeaturedAuthorDto> Autores { get; set; } = new();
    public string ErrorMessage { get; set; }
}

public class AdminAuthorFormVM
{
    public int? Id { get; set; }

    [Display(Name = "Nome")]
    [Required(ErrorMessage = "Informe o nome do autor.")]
    [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres.")]
    public string Nome { get; set; }

    [Display(Name = "Descrição")]
    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    public string Descricao { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;

    [Display(Name = "Imagem")]
    public IFormFile Imagem { get; set; }

    public string ImagemAtualUrl { get; set; }

    public bool IsEdit => Id.HasValue;
}

// ---------- Destaque do mês ----------
public class AdminFeaturedBookVM
{
    public FeaturedBookDto Atual { get; set; }
    public List<BookDto> Livros { get; set; } = new();

    [Display(Name = "Livro")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um livro.")]
    public int LivroId { get; set; }

    public string ErrorMessage { get; set; }
}

// ---------- Componente de upload ----------
public class ImageInputVM
{
    public string Field { get; set; }
    public string Label { get; set; }
    public string CurrentUrl { get; set; }
    public bool Required { get; set; }
    public string Hint { get; set; } = "JPG, PNG, WEBP ou GIF · até 5 MB";
    public bool Round { get; set; }
}
