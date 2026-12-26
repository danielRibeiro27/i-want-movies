using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Presenters;

public class ViewMovieReviewsPresenter : IViewMovieReviewsOutputPort
{
    public ViewMovieReviewsOutput Present(List<Review> reviews, List<Rating> ratings, int totalCount)
    {
        var ratingByUser = ratings.ToDictionary(rating => rating.UserId, rating => rating.Value);
        var items = reviews.Select(review => ReviewItemMapper.ToItem(
            review,
            ratingByUser.TryGetValue(review.UserId, out var value) ? value : null));
        return new([.. items], totalCount);
    }
}
