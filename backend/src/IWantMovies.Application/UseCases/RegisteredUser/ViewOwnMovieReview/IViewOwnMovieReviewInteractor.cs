namespace IWantMovies.Api.Interactors;

public interface IViewOwnMovieReviewInteractor
{
    Task<ViewOwnMovieReviewOutput> ExecuteAsync(ViewOwnMovieReviewInput input);
}
