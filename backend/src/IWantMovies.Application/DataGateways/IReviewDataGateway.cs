using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface IReviewDataGateway
{
    // Newest first, with the User of each review loaded.
    Task<(List<Review> Reviews, int TotalCount)> GetByMovie(int movieId, int page, int pageSize);

    Task<Review?> GetByUserAndMovie(int userId, int movieId);

    // Saves both or neither, replacing what the user already had for the movie. Returns the review ID.
    Task<int> CreateOrUpdate(Review review, Rating rating);

    // Returns false when the review does not exist or belongs to someone else.
    Task<bool> Delete(int userId, int reviewId);
}
