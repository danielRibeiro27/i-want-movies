namespace IWantMovies.Api.Interactors;

public interface IDeleteReviewInteractor
{
    Task<DeleteReviewOutput> ExecuteAsync(DeleteReviewInput input);
}
