using System.Globalization;
using IWantMovies.Api.Models;

namespace IWantMovies.Api.Infrastructure;

public class MovieCsvInDiskRepository : IMovieRepository
{
    private readonly string _movieDatasetPath = Environment.GetEnvironmentVariable("MOVIE_CSV_PATH")
        ?? "/local-data/movies.csv";

    public MovieCsvInDiskRepository()
    {
        if (!File.Exists(_movieDatasetPath))
            throw new FileNotFoundException("Movie dataset not found.", _movieDatasetPath);
    }

    internal static Movie? ParseMovie(string line)
    {
        var fields = ParseCsvLine(line);

        if (fields.Count < 16 ||
            !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) ||
            !DateTime.TryParse(fields[5], CultureInfo.InvariantCulture, DateTimeStyles.None, out var releaseDate))
        {
            return null;
        }

        return new Movie
        {
            Id = id,
            Title = fields[1],
            ReleaseDate = releaseDate,
            Genres = fields[15],
            Overview = fields[12],
            PosterPath = fields.Count > 27 ? fields[27] : null
        };
    }

    private static List<string> ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var field = new System.Text.StringBuilder();
        var insideQuotes = false;

        foreach (var character in line)
        {
            if (character == '"')
            {
                insideQuotes = !insideQuotes;
            }
            else if (character == ',' && !insideQuotes)
            {
                fields.Add(field.ToString().Trim());
                field.Clear();
            }
            else
            {
                field.Append(character);
            }
        }

        fields.Add(field.ToString().Trim());
        return fields;
    }

    public async Task<(List<Movie> Movies, int TotalCount)> SearchByTitle(string title, int pageNumber, int pageSize)
    {
        var lines = await File.ReadAllLinesAsync(_movieDatasetPath);
        var matches = lines
            .Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseMovie)
            .Where(movie => movie is not null)
            .Select(movie => movie!)
            .Where(movie => string.IsNullOrWhiteSpace(title) ||
                movie.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
            .ToList();
        var page = matches
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        return (page, matches.Count);
    }

    public async Task<(List<Movie> Movies, int TotalCount)> SearchByOverview(string overview, int pageNumber, int pageSize)
    {
        var lines = await File.ReadAllLinesAsync(_movieDatasetPath);
        var matches = lines
            .Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseMovie)
            .Where(movie => movie is not null)
            .Select(movie => movie!)
            .Where(movie => string.IsNullOrWhiteSpace(overview) ||
                movie.Overview.Contains(overview, StringComparison.OrdinalIgnoreCase))
            .ToList();
        var page = matches
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        return (page, matches.Count);
    }

    public Task<Movie?> SearchById(string id)
    {
        throw new NotImplementedException();
    }
}
