using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IWantMovies.Api.Infrastructure;

public class RatingDataGateway(AppDbContext database) : IRatingDataGateway
{
    public Task<List<Rating>> GetByMovieAndUsers(int movieId, IReadOnlyCollection<int> userIds) =>
        database.Ratings
            .AsNoTracking()
            .Where(rating => rating.MovieId == movieId && userIds.Contains(rating.UserId))
            .ToListAsync();
}
