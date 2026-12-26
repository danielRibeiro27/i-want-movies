namespace IWantMovies.Domain.Entities;

public class Review
{
    public const int MaxTitleLength = 100;
    public const int MaxContentLength = 5000;

    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int MovieId { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
