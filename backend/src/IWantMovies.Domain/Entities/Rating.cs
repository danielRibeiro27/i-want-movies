namespace IWantMovies.Domain.Entities;

public class Rating
{
    public const int MinValue = 1;
    public const int MaxValue = 10;

    public int Id { get; set; }
    public int UserId { get; set; }
    public int MovieId { get; set; }
    public int Value { get; set; }
}
