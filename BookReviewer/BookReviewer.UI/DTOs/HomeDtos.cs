namespace BookReviewer.UI.DTOs;

// GET home: tudo o que a Home precisa em uma única chamada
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

public class BannerDto
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public string ImagemUrl { get; set; }
    public string Link { get; set; }
    public bool Ativo { get; set; }
}

public class FeaturedAuthorDto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public string ImagemUrl { get; set; }
    public bool Ativo { get; set; }
}
