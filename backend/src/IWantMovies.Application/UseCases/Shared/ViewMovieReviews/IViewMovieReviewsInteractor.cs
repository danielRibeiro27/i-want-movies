namespace IWantMovies.Api.Interactors;

public interface IViewMovieReviewsInteractor
{
    Task<ViewMovieReviewsOutput?> ExecuteAsync(ViewMovieReviewsInput input);
}
