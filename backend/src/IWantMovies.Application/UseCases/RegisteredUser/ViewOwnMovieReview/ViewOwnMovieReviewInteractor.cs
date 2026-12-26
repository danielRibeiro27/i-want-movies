namespace IWantMovies.Api.Interactors;

public class ViewOwnMovieReviewInteractor : IViewOwnMovieReviewInteractor
{
    private readonly IReviewDataGateway _reviews;
    private readonly IRatingDataGateway _ratings;
    private readonly IViewOwnMovieReviewOutputPort _presenter;

    public ViewOwnMovieReviewInteractor(IReviewDataGateway reviews, IRatingDataGateway ratings, IViewOwnMovieReviewOutputPort presenter)
    {
        _reviews = reviews;
        _ratings = ratings;
        _presenter = presenter;
    }

    public async Task<ViewOwnMovieReviewOutput> ExecuteAsync(ViewOwnMovieReviewInput input)
    {
        var review = await _reviews.GetByUserAndMovie(input.UserId, input.MovieId);
        var ratings = await _ratings.GetByMovieAndUsers(input.MovieId, [input.UserId]);
        return _presenter.Present(review, ratings.FirstOrDefault());
    }
}
