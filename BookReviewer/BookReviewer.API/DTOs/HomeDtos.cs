namespace BookReviewer.API.DTOs;

/// <summary>GET api/home: todos os dados da Home em uma única chamada.</summary>
public class HomeDto
{
    public List<BannerDto> Banners { get; set; } = new();
    public HomeStatsDto Estatisticas { get; set; }
    public BookDto DestaqueDoMes { get; set; }
    public List<BookDto> Livros { get; set; } = new();
    public List<FeaturedAuthorDto> AutoresDestaque { get; set; } = new();
    public List<ReviewDto> UltimasReviews { get; set; } = new();
}

public class HomeStatsDto
{
    public int TotalReviews { get; set; }
    public int TotalLivros { get; set; }
    public int TotalUsuarios { get; set; }
    public int TotalGeneros { get; set; }
}

/// <summary>GET api/admin/dashboard.</summary>
public class DashboardDto
{
    public int TotalUsuarios { get; set; }
    public int TotalLivros { get; set; }
    public int TotalReviews { get; set; }
    public int TotalFavoritos { get; set; }
    public FeaturedBookDto DestaqueDoMes { get; set; }
    public List<ReviewDto> ReviewsRecentes { get; set; } = new();
}
