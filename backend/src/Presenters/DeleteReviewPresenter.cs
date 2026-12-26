using IWantMovies.Api.Interactors;

namespace IWantMovies.Api.Presenters;

public class DeleteReviewPresenter : IDeleteReviewOutputPort
{
    public DeleteReviewOutput Present(bool success) => new(success);
}
