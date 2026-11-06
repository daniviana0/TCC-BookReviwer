using System.Net.Http.Headers;
using BookReviewer.UI.Models;
using BookReviewer.UI.Services.Implementations;
using BookReviewer.UI.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BookReviewer.UI.Infrastructure;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra os Services que consomem a BookReviewer.API como typed HttpClients.
    /// URL base e timeout vêm só de ApiSettings (appsettings.json).
    /// </summary>
    public static IServiceCollection AddBookReviewerApiClients(this IServiceCollection services)
    {
        services.AddHttpClient<IAuthService, AuthService>(ConfigureClient);
        services.AddHttpClient<IHomeService, HomeService>(ConfigureClient);
        services.AddHttpClient<IBookService, BookService>(ConfigureClient);
        services.AddHttpClient<IReviewService, ReviewService>(ConfigureClient);
        services.AddHttpClient<IFavoriteService, FavoriteService>(ConfigureClient);
        services.AddHttpClient<IProfileService, ProfileService>(ConfigureClient);

        // Área administrativa
        services.AddHttpClient<IDashboardService, DashboardService>(ConfigureClient);
        services.AddHttpClient<IUserService, UserService>(ConfigureClient);
        services.AddHttpClient<IBannerService, BannerService>(ConfigureClient);
        services.AddHttpClient<IFeaturedAuthorService, FeaturedAuthorService>(ConfigureClient);
        services.AddHttpClient<IFeaturedBookService, FeaturedBookService>(ConfigureClient);
        return services;
    }

    private static void ConfigureClient(IServiceProvider sp, HttpClient client)
    {
        var settings = sp.GetRequiredService<IOptions<ApiSettings>>().Value;
        client.BaseAddress = new Uri(settings.BaseUrl.TrimEnd('/') + "/");
        client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds > 0 ? settings.TimeoutSeconds : 30);
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }
}
