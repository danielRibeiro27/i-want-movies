using IWantMovies.Api.Models;

namespace IWantMovies.Api.Infrastructure;

// Reads the CSV once, on creation, so it must be registered as a singleton.
public class MovieCsvInMemoryRepository : IMovieRepository
{
    private readonly List<Movie> _movies;

    public MovieCsvInMemoryRepository()
    {
        var movieDatasetPath = Environment.GetEnvironmentVariable("MOVIE_CSV_PATH")
            ?? "/local-data/movies.csv";

        if (!File.Exists(movieDatasetPath))
            throw new FileNotFoundException("Movie dataset not found.", movieDatasetPath);

        _movies = File.ReadLines(movieDatasetPath)
            .Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(MovieCsvInDiskRepository.ParseMovie)
            .OfType<Movie>()
            .ToList();
    }

    public Task<List<Movie>> SearchByTitle(string title)
    {
        return Task.FromResult(_movies
            .Where(movie => movie.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
            .ToList());
    }

    public Task<List<Movie>> SearchByOverview(string overview)
    {
        return Task.FromResult(_movies
            .Where(movie => movie.Overview.Contains(overview, StringComparison.OrdinalIgnoreCase))
            .ToList());
    }

    public Task<Movie?> SearchById(string id)
    {
        if (!int.TryParse(id, out var movieId))
            return Task.FromResult<Movie?>(null);

        return Task.FromResult(_movies.FirstOrDefault(movie => movie.Id == movieId));
    }
}
