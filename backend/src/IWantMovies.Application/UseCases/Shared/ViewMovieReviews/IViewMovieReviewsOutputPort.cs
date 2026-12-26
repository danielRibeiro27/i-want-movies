using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface IViewMovieReviewsOutputPort
{
    ViewMovieReviewsOutput Present(List<Review> reviews, List<Rating> ratings, int totalCount);
}
