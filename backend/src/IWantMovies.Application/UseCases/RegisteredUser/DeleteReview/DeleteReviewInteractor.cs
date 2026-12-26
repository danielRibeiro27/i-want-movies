namespace IWantMovies.Api.Interactors;

public class DeleteReviewInteractor : IDeleteReviewInteractor
{
    private readonly IReviewDataGateway _reviews;
    private readonly IDeleteReviewOutputPort _presenter;

    public DeleteReviewInteractor(IReviewDataGateway reviews, IDeleteReviewOutputPort presenter)
    {
        _reviews = reviews;
        _presenter = presenter;
    }

    public async Task<DeleteReviewOutput> ExecuteAsync(DeleteReviewInput input)
    {
        return _presenter.Present(await _reviews.Delete(input.UserId, input.ReviewId));
    }
}
