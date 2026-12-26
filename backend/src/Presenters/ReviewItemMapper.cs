using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Presenters;

internal static class ReviewItemMapper
{
    public static ReviewItem ToItem(Review review, int? rating) => new(
        review.Id,
        review.User?.Name ?? string.Empty,
        review.Title,
        review.Content,
        rating,
        review.CreatedAt,
        review.UpdatedAt);
}
