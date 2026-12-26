namespace IWantMovies.Api.Interactors;

public record ReviewItem(
    int Id,
    string UserName,
    string Title,
    string Content,
    int? Rating,
    DateTime CreatedAt,
    DateTime UpdatedAt);
