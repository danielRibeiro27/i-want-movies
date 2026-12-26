using IWantMovies.Api.Authentication;
using IWantMovies.Api.Infrastructure;
using IWantMovies.Api.Interactors;
using IWantMovies.Api.Presenters;
using IWantMovies.Api.Options;
using Elastic.Clients.Elasticsearch;
using IWantMovies.Domain.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Elastic.Transport;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<ElasticsearchOptions>()
    .Bind(builder.Configuration.GetSection(ElasticsearchOptions.SectionName));

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins("http://localhost:4200")
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services
    .AddAuthentication(DevelopmentAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, DevelopmentAuthenticationHandler>(DevelopmentAuthenticationHandler.SchemeName, null);
builder.Services.AddAuthorization();

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connection = new SqliteConnectionStringBuilder(
        serviceProvider.GetRequiredService<IConfiguration>().GetConnectionString("Default"));
    // A relative path is always inside the API folder, wherever the API is started from.
    connection.DataSource = Path.Combine(builder.Environment.ContentRootPath, connection.DataSource);
    options.UseSqlite(connection.ToString());
});

builder.Services.AddSingleton<IExecutionLogger, FileExecutionLogger>();
builder.Services.AddSingleton(serviceProvider =>
    CreateElasticsearchClient(
        serviceProvider.GetRequiredService<IOptions<ElasticsearchOptions>>().Value));

builder.Services.AddSingleton<IMovieRepository, MovieCsvInMemoryRepository>();

builder.Services.AddScoped<ISearchByTitleInteractor, SearchByTitleInteractor>();
builder.Services.AddScoped<ISearchByOverviewInteractor, SearchByOverviewInteractor>();
builder.Services.AddScoped<ISearchByIdInteractor, SearchByIdInteractor>();
builder.Services.AddScoped<ISearchByTitlePresenter, SearchByTitlePresenter>();
builder.Services.AddScoped<ISearchByOverviewPresenter, SearchByOverviewPresenter>();
builder.Services.AddScoped<ISearchByIdPresenter, SearchByIdPresenter>();

builder.Services.AddScoped<IReviewDataGateway, ReviewDataGateway>();
builder.Services.AddScoped<IRatingDataGateway, RatingDataGateway>();
builder.Services.AddScoped<IViewMovieReviewsInteractor, ViewMovieReviewsInteractor>();
builder.Services.AddScoped<IViewOwnMovieReviewInteractor, ViewOwnMovieReviewInteractor>();
builder.Services.AddScoped<ICreateOrUpdateReviewInteractor, CreateOrUpdateReviewInteractor>();
builder.Services.AddScoped<IDeleteReviewInteractor, DeleteReviewInteractor>();
builder.Services.AddScoped<IViewMovieReviewsOutputPort, ViewMovieReviewsPresenter>();
builder.Services.AddScoped<IViewOwnMovieReviewOutputPort, ViewOwnMovieReviewPresenter>();
builder.Services.AddScoped<ICreateOrUpdateReviewOutputPort, CreateOrUpdateReviewPresenter>();
builder.Services.AddScoped<IDeleteReviewOutputPort, DeleteReviewPresenter>();
builder.Services.AddScoped<IViewRandomMoviesInteractor, ViewRandomMoviesInteractor>();
builder.Services.AddScoped<IViewRandomMoviesOutputPort, ViewRandomMoviesPresenter>();

builder.Services.AddScoped<IWatchlistDataGateway, WatchlistDataGateway>();
builder.Services.AddScoped<IFavoriteDataGateway, FavoriteDataGateway>();
builder.Services.AddScoped<IAddMovieToWatchlistInteractor, AddMovieToWatchlistInteractor>();
builder.Services.AddScoped<IAddMovieToWatchlistOutputPort, AddMovieToWatchlistPresenter>();
builder.Services.AddScoped<IRemoveMovieFromWatchlistInteractor, RemoveMovieFromWatchlistInteractor>();
builder.Services.AddScoped<IRemoveMovieFromWatchlistOutputPort, RemoveMovieFromWatchlistPresenter>();
builder.Services.AddScoped<IViewWatchlistInteractor, ViewWatchlistInteractor>();
builder.Services.AddScoped<IViewWatchlistOutputPort, ViewWatchlistPresenter>();
builder.Services.AddScoped<IMarkAsFavoriteInteractor, MarkAsFavoriteInteractor>();
builder.Services.AddScoped<IMarkAsFavoriteOutputPort, MarkAsFavoritePresenter>();
builder.Services.AddScoped<IRemoveFavoriteInteractor, RemoveFavoriteInteractor>();
builder.Services.AddScoped<IRemoveFavoriteOutputPort, RemoveFavoritePresenter>();

//Share one instance between startup indexing and API repository requests.
// builder.Services.AddSingleton<ElasticsearchService>();
// builder.Services.AddSingleton<IMovieRepository>(serviceProvider =>
//     serviceProvider.GetRequiredService<ElasticsearchService>());

// //The host awaits indexing during startup before it begins serving requests.
// builder.Services.AddHostedService<ElasticsearchService>(serviceProvider =>
//     serviceProvider.GetRequiredService<ElasticsearchService>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); //defaults to http://localhost:7176/openapi/v1.json

    using var scope = app.Services.CreateScope();
    var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    database.Database.Migrate();
    if (!database.Users.Any(user => user.Id == DevelopmentAuthenticationHandler.UserId))
    {
        database.Users.Add(new User
        {
            Id = DevelopmentAuthenticationHandler.UserId,
            Name = DevelopmentAuthenticationHandler.UserName
        });
        database.SaveChanges();
    }
}

/////////////////////////////////////////////////////////////////////////////

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "Hello World!");

app.MapControllers();

app.Run();

///////////////////////////////////////////////////////////////////////////////////

static ElasticsearchClient CreateElasticsearchClient(ElasticsearchOptions options)
{
    if (string.IsNullOrWhiteSpace(options.Url))
    {
        throw new InvalidOperationException("Elasticsearch URL não configurada.");
    }

    var endpoint = new Uri(options.Url);
    var settings = new ElasticsearchClientSettings(endpoint)
        .Authentication(new BasicAuthentication(options.Username, options.Password));

    // HTTP development endpoints do not need TLS certificate pinning.
    if (string.Equals(endpoint.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
    {
        if (string.IsNullOrWhiteSpace(options.CertificateAuthorityPem))
        {
            throw new InvalidOperationException("Elasticsearch CA certificate not configured.");
        }

        // Elastic.Transport pins the CA by its SHA-256 fingerprint
        using var caCertificate = X509Certificate2.CreateFromPem(options.CertificateAuthorityPem);
        settings.CertificateFingerprint(caCertificate.GetCertHashString(HashAlgorithmName.SHA256));
    }
    return new ElasticsearchClient(settings);
}
