namespace BookReviewer.UI.DTOs;

// GET admin/dashboard
public class DashboardDto
{
    public int TotalUsuarios { get; set; }
    public int TotalLivros { get; set; }
    public int TotalReviews { get; set; }
    public int TotalFavoritos { get; set; }
    public FeaturedBookDto DestaqueDoMes { get; set; }
    public List<ReviewDto> ReviewsRecentes { get; set; } = new();
}

// GET users, GET users/{id}
public class UserAdminDto
{
    public string Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Perfil { get; set; }
    public bool Ativo { get; set; }
    public int TotalReviews { get; set; }
    public int TotalFavoritos { get; set; }
    public DateTime DataCadastro { get; set; }
}

// GET featured-book / PUT featured-book
public class FeaturedBookDto
{
    public int Mes { get; set; }
    public int Ano { get; set; }
    public DateTime DataDefinicao { get; set; }
    public BookDto Livro { get; set; }
}

public class SetFeaturedBookDto
{
    public int LivroId { get; set; }
}

// POST/PUT books (multipart/form-data)
public class BookFormRequestDto
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public string Genero { get; set; }
    public string Sinopse { get; set; }
    public IFormFile Capa { get; set; }
    public bool RemoverCapa { get; set; }
}

// POST/PUT banners (multipart/form-data)
public class BannerFormRequestDto
{
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public string Link { get; set; }
    public bool Ativo { get; set; }
    public IFormFile Imagem { get; set; }
}

// POST/PUT featured-authors (multipart/form-data)
public class FeaturedAuthorFormRequestDto
{
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public bool Ativo { get; set; }
    public IFormFile Imagem { get; set; }
}
