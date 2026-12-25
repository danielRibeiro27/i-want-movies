using System.Text.Json;
using IWantMovies.Api.Models;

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

    public Task<List<Movie>> SearchByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return Task.FromResult(_movies);

        List<Movie> results = _movies
            .Where(movie => movie.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Task.FromResult(results);
    }

    public Task<List<Movie>> SearchByOverview(string overview)
    {
        if (string.IsNullOrWhiteSpace(overview))
            return Task.FromResult(_movies);

        List<Movie> results = _movies
            .Where(movie => movie.Overview.Contains(overview, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Task.FromResult(results);
    }

    public Task<Movie?> SearchById(string id)
    {
        if (!int.TryParse(id, out var movieId))
            return Task.FromResult<Movie?>(null);

        return Task.FromResult(_movies.FirstOrDefault(movie => movie.Id == movieId));
    }
}
