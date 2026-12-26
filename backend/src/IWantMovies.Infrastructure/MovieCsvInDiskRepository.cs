using System.Globalization;
using IWantMovies.Domain.Entities;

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
            PosterPath = fields.Count > 27 ? fields[27] : null,
            Bio = ParseText(fields, 14),
            Classification = ParseText(fields, 29),
            LengthInMinutes = (int?)ParseNumber(fields, 7),
            Tags = ParseList(fields, 28, '|'),
            Directors = ParseList(fields, 20, ','),
            Writers = ParseList(fields, 22, ','),
            Rating = ParseNumber(fields, 25),
            RatingCount = (int?)ParseNumber(fields, 26)
        };
    }

    private static string? ParseText(List<string> fields, int index) =>
        index < fields.Count && fields[index].Length > 0 ? fields[index] : null;

    // The dataset uses 0 for unknown numbers.
    private static double? ParseNumber(List<string> fields, int index) =>
        double.TryParse(ParseText(fields, index), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && number > 0
            ? number
            : null;

    private static List<string> ParseList(List<string> fields, int index, char separator) =>
        [.. (ParseText(fields, index) ?? "").Split(separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];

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

    public async Task<List<Movie>> GetRandom(int count)
    {
        var lines = await File.ReadAllLinesAsync(_movieDatasetPath);
        return lines
            .Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseMovie)
            .OfType<Movie>()
            .OrderBy(_ => Random.Shared.Next())
            .Take(count)
            .ToList();
    }

    public Task<Movie?> SearchById(string id)
    {
        throw new NotImplementedException();
    }
}
