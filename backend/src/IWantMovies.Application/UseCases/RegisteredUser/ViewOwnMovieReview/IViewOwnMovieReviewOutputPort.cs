using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface IViewOwnMovieReviewOutputPort
{
    ViewOwnMovieReviewOutput Present(Review? review, Rating? rating);
}
