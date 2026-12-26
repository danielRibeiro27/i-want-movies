using System.Text.Json;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Infrastructure;

public class MovieRepository : IMovieRepository
{
    private readonly List<Movie> _movies;
    private const string MovieDatasetPath = "C:\\Data\\movies.json";

    public MovieRepository()
    {
        if (File.Exists(MovieDatasetPath))
        {
            var json = File.ReadAllText(MovieDatasetPath);
            _movies = JsonSerializer.Deserialize<List<Movie>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<Movie>();
        }
        else
        {
            _movies = new List<Movie>
            {
                new() { Id = 1, Title = "The Matrix", ReleaseDate = new DateTime(1999, 1, 1), Genres = "Sci-Fi", Overview = "A computer hacker discovers that reality is a simulation and joins the fight against the machines." },
                new() { Id = 2, Title = "Inception", ReleaseDate = new DateTime(2010, 1, 1), Genres = "Sci-Fi", Overview = string.Empty },
                new() { Id = 3, Title = "The Godfather", ReleaseDate = new DateTime(1972, 1, 1), Genres = "Drama", Overview = string.Empty },
                new() { Id = 4, Title = "Pulp Fiction", ReleaseDate = new DateTime(1994, 1, 1), Genres = "Crime", Overview = string.Empty }
            };
        }
    }

    public Task<(List<Movie> Movies, int TotalCount)> SearchByTitle(string title, int pageNumber, int pageSize)
    {
        var matches = _movies
            .Where(movie => string.IsNullOrWhiteSpace(title) ||
                movie.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
            .ToList();
        var page = matches
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        return Task.FromResult((page, matches.Count));
    }

    public Task<(List<Movie> Movies, int TotalCount)> SearchByOverview(string overview, int pageNumber, int pageSize)
    {
        var matches = _movies
            .Where(movie => string.IsNullOrWhiteSpace(overview) ||
                movie.Overview.Contains(overview, StringComparison.OrdinalIgnoreCase))
            .ToList();
        var page = matches
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        return Task.FromResult((page, matches.Count));
    }

    public Task<List<Movie>> GetRandom(int count) =>
        Task.FromResult(_movies.OrderBy(_ => Random.Shared.Next()).Take(count).ToList());

    public Task<Movie?> SearchById(string id)
    {
        if (!int.TryParse(id, out var movieId))
            return Task.FromResult<Movie?>(null);

        return Task.FromResult(_movies.FirstOrDefault(movie => movie.Id == movieId));
    }
}
