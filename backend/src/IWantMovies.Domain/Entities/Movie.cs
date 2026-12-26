namespace IWantMovies.Domain.Entities;

public class Movie
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public required string Genres { get; set; }
    public required string Overview { get; set; }
    public string? PosterPath { get; set; }
    public string? Bio { get; set; }
    public string? Classification { get; set; }
    public int? LengthInMinutes { get; set; }
    public List<string> Tags { get; set; } = [];
    public List<string> Directors { get; set; } = [];
    public List<string> Writers { get; set; } = [];
    public double? Rating { get; set; }
    public int? RatingCount { get; set; }
}
