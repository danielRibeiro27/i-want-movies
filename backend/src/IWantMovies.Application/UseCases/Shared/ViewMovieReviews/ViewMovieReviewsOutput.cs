namespace IWantMovies.Api.Interactors;

public record ViewMovieReviewsOutput(List<ReviewItem> Reviews, int TotalCount);
