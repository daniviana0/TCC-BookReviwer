using BookReviewer.UI.DTOs;

namespace BookReviewer.UI.ViewModels;

public class HomeVM
{
    public List<BannerDto> Banners { get; set; } = new();
    public HomeStatsDto Estatisticas { get; set; }
    public BookDto DestaqueDoMes { get; set; }
    public List<BookDto> Livros { get; set; } = new();
    public List<FeaturedAuthorDto> AutoresDestaque { get; set; } = new();
    public List<ReviewDto> UltimasReviews { get; set; } = new();
    public string ErrorMessage { get; set; }
}

public class BooksIndexVM
{
    public List<BookDto> Livros { get; set; } = new();
    public List<string> Generos { get; set; } = new();
    public string Busca { get; set; }
    public string GeneroSelecionado { get; set; }
    public string ErrorMessage { get; set; }
}

public class BookDetailsVM
{
    public BookDto Livro { get; set; }
    public ReviewDto MinhaReview { get; set; }
    public List<ReviewDto> OutrasReviews { get; set; } = new();
    public ReviewFormVM Form { get; set; } = new();
    public string ReviewsErrorMessage { get; set; }
}

public class FavoritesVM
{
    public List<BookDto> Livros { get; set; } = new();
    public string ErrorMessage { get; set; }
}

public class ProfileVM
{
    public ProfileDto Perfil { get; set; }
    public List<ReviewDto> ReviewsRecentes { get; set; } = new();
    public string ErrorMessage { get; set; }
}

public class TrendsVM
{
    public List<GenreShelfVM> Prateleiras { get; set; } = new();
    public string ErrorMessage { get; set; }
}

public class GenreShelfVM
{
    public string Genero { get; set; }
    public List<BookDto> Livros { get; set; } = new();
}
