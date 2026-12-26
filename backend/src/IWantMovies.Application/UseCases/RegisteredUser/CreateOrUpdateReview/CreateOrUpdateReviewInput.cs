namespace IWantMovies.Api.Interactors;

public record CreateOrUpdateReviewInput(int UserId, int MovieId, string Title, string Content, int Rating);
