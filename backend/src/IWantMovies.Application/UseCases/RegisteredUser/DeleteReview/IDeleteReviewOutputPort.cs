namespace IWantMovies.Api.Interactors;

public interface IDeleteReviewOutputPort
{
    DeleteReviewOutput Present(bool success);
}
