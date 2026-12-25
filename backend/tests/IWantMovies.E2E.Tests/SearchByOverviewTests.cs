using System.Text.Json;
using Elastic.Clients.Elasticsearch;
using IWantMovies.Api.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IWantMovies.E2E.Tests;

[TestClass]
public class SearchByOverviewTests
{
    // Dedicated index: it is reset on startup, so it must never be the real "movies" index.
    private const string TestIndexName = "movies-e2e-tests";

    private static string _csvPath = string.Empty;
    private static string? _originalCsvPath;

    [ClassInitialize]
    public static void ClassInitialize(TestContext context)
    {
        _csvPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.csv");
        File.WriteAllLines(_csvPath,
        [
            "c0,c1,c2,c3,c4,c5,c6,c7,c8,c9,c10,c11,c12,c13,c14,c15",
            "1,The Matrix,,,,1999-03-31,,,,,,,A computer hacker discovers the truth,,,Sci-Fi",
            "2,The Godfather,,,,1972-03-24,,,,,,,A crime family changes hands,,,Drama"
        ]);

        _originalCsvPath = Environment.GetEnvironmentVariable("MOVIE_CSV_PATH");
        Environment.SetEnvironmentVariable("MOVIE_CSV_PATH", _csvPath);
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        Environment.SetEnvironmentVariable("MOVIE_CSV_PATH", _originalCsvPath);
        File.Delete(_csvPath);
    }

    [TestMethod]
    public async Task SearchByOverview_JsonRepository_ReturnsMatrix()
    {
        using var factory = CreateFactory(services =>
            services.AddSingleton<IMovieRepository, MovieRepository>());

        await AssertSearchReturnsOnlyMatrix(factory);
    }

    [TestMethod]
    public async Task SearchByOverview_CsvRepository_ReturnsMatrix()
    {
        using var factory = CreateFactory(services =>
            services.AddSingleton<IMovieRepository, MovieCsvInDiskRepository>());

        await AssertSearchReturnsOnlyMatrix(factory);
    }

    [TestMethod]
    public async Task SearchByOverview_ElasticsearchRepository_ReturnsMatrix()
    {
        using var factory = CreateFactory(services =>
        {
            services.AddSingleton<ElasticsearchService>();
            services.AddSingleton<IMovieRepository>(provider => provider.GetRequiredService<ElasticsearchService>());
            services.AddHostedService(provider => provider.GetRequiredService<ElasticsearchService>());
        });

        // Newly indexed documents are only searchable after a refresh.
        var elasticsearch = factory.Services.GetRequiredService<ElasticsearchClient>();
        await elasticsearch.Indices.RefreshAsync(TestIndexName);

        await AssertSearchReturnsOnlyMatrix(factory);
    }

    private static WebApplicationFactory<Program> CreateFactory(Action<IServiceCollection> addRepository) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Elasticsearch:IndexName", TestIndexName);
            builder.UseSetting("Elasticsearch:ResetIndexOnStartup", "true");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IMovieRepository>();
                addRepository(services);
            });
        });

    private static async Task AssertSearchReturnsOnlyMatrix(WebApplicationFactory<Program> factory)
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/movies/search/overview?overview=hacker");
        var body = await response.Content.ReadAsStringAsync();

        Assert.IsTrue(response.IsSuccessStatusCode, $"{(int)response.StatusCode}: {body}");

        using var json = JsonDocument.Parse(body);
        var titles = json.RootElement.GetProperty("results").GetProperty("movies")
            .EnumerateArray()
            .Select(movie => movie.GetProperty("title").GetString())
            .ToList();

        CollectionAssert.AreEqual(new[] { "The Matrix" }, titles);
    }
}
