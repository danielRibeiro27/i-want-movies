using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Presenters;

public class ViewOwnMovieReviewPresenter : IViewOwnMovieReviewOutputPort
{
    public ViewOwnMovieReviewOutput Present(Review? review, Rating? rating) =>
        new(review is null ? null : ReviewItemMapper.ToItem(review, rating?.Value));
}
