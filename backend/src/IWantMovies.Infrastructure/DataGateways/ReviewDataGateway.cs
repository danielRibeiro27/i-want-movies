using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IWantMovies.Api.Infrastructure;

public class ReviewDataGateway(AppDbContext database) : IReviewDataGateway
{
    public async Task<(List<Review> Reviews, int TotalCount)> GetByMovie(int movieId, int page, int pageSize)
    {
        var matches = database.Reviews.AsNoTracking().Where(review => review.MovieId == movieId);
        var totalCount = await matches.CountAsync();
        var reviews = await matches
            .Include(review => review.User)
            .OrderByDescending(review => review.CreatedAt)
            .ThenByDescending(review => review.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return (reviews, totalCount);
    }

    public Task<Review?> GetByUserAndMovie(int userId, int movieId) =>
        database.Reviews
            .AsNoTracking()
            .Include(review => review.User)
            .FirstOrDefaultAsync(review => review.UserId == userId && review.MovieId == movieId);

    public async Task<int> CreateOrUpdate(Review review, Rating rating)
    {
        var now = DateTime.UtcNow;
        var savedReview = await database.Reviews
            .FirstOrDefaultAsync(saved => saved.UserId == review.UserId && saved.MovieId == review.MovieId);
        var savedRating = await database.Ratings
            .FirstOrDefaultAsync(saved => saved.UserId == rating.UserId && saved.MovieId == rating.MovieId);

        if (savedReview is null)
        {
            review.CreatedAt = now;
            savedReview = database.Reviews.Add(review).Entity;
        }

        savedReview.Title = review.Title;
        savedReview.Content = review.Content;
        savedReview.UpdatedAt = now;

        savedRating ??= database.Ratings.Add(rating).Entity;
        savedRating.Value = rating.Value;

        // A single SaveChanges is one transaction, so the review and the rating are saved together.
        await database.SaveChangesAsync();
        return savedReview.Id;
    }

    public async Task<bool> Delete(int userId, int reviewId) =>
        await database.Reviews
            .Where(review => review.Id == reviewId && review.UserId == userId)
            .ExecuteDeleteAsync() > 0;
}
