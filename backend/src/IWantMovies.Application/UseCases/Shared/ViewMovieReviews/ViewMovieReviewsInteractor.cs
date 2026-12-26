using System.Globalization;
using IWantMovies.Api.Infrastructure;

namespace IWantMovies.Api.Interactors;

public class ViewMovieReviewsInteractor : IViewMovieReviewsInteractor
{
    private readonly IMovieRepository _movies;
    private readonly IReviewDataGateway _reviews;
    private readonly IRatingDataGateway _ratings;
    private readonly IViewMovieReviewsOutputPort _presenter;

    public ViewMovieReviewsInteractor(IMovieRepository movies, IReviewDataGateway reviews, IRatingDataGateway ratings, IViewMovieReviewsOutputPort presenter)
    {
        _movies = movies;
        _reviews = reviews;
        _ratings = ratings;
        _presenter = presenter;
    }

    public async Task<ViewMovieReviewsOutput?> ExecuteAsync(ViewMovieReviewsInput input)
    {
        // Null tells the caller that the movie does not exist.
        if (await _movies.SearchById(input.MovieId.ToString(CultureInfo.InvariantCulture)) is null)
            return null;

        var (reviews, totalCount) = await _reviews.GetByMovie(input.MovieId, input.Page, input.PageSize);
        var ratings = await _ratings.GetByMovieAndUsers(input.MovieId, [.. reviews.Select(review => review.UserId)]);
        return _presenter.Present(reviews, ratings, totalCount);
    }
}
