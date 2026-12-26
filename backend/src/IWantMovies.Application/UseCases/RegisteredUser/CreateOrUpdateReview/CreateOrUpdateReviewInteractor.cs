using System.Globalization;
using IWantMovies.Api.Infrastructure;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public class CreateOrUpdateReviewInteractor : ICreateOrUpdateReviewInteractor
{
    private readonly IMovieRepository _movies;
    private readonly IReviewDataGateway _reviews;
    private readonly ICreateOrUpdateReviewOutputPort _presenter;

    public CreateOrUpdateReviewInteractor(IMovieRepository movies, IReviewDataGateway reviews, ICreateOrUpdateReviewOutputPort presenter)
    {
        _movies = movies;
        _reviews = reviews;
        _presenter = presenter;
    }

    public async Task<CreateOrUpdateReviewOutput> ExecuteAsync(CreateOrUpdateReviewInput input)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input.Title);
        ArgumentException.ThrowIfNullOrWhiteSpace(input.Content);
        ArgumentOutOfRangeException.ThrowIfLessThan(input.Rating, Rating.MinValue);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(input.Rating, Rating.MaxValue);

        var title = input.Title.Trim();
        var content = input.Content.Trim();
        ArgumentOutOfRangeException.ThrowIfGreaterThan(title.Length, Review.MaxTitleLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(content.Length, Review.MaxContentLength);

        // A null review ID tells the caller that the movie does not exist.
        if (await _movies.SearchById(input.MovieId.ToString(CultureInfo.InvariantCulture)) is null)
            return _presenter.Present(null);

        var reviewId = await _reviews.CreateOrUpdate(
            new Review { UserId = input.UserId, MovieId = input.MovieId, Title = title, Content = content },
            new Rating { UserId = input.UserId, MovieId = input.MovieId, Value = input.Rating });
        return _presenter.Present(reviewId);
    }
}
