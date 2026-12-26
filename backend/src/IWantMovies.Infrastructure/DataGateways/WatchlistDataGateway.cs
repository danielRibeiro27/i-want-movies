using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IWantMovies.Api.Infrastructure;

public class WatchlistDataGateway(AppDbContext database) : IWatchlistDataGateway
{
    public async Task<(List<Watchlist> Entries, int TotalCount)> GetByUser(int userId, int page, int pageSize)
    {
        var matches = database.Watchlist.Where(entry => entry.UserId == userId);
        var entries = await matches.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (entries, await matches.CountAsync());
    }

    public async Task<int> Add(Watchlist entry)
    {
        database.Watchlist.Add(entry);
        await database.SaveChangesAsync();
        return entry.Id;
    }

    public async Task<bool> Remove(int userId, int movieId) =>
        await database.Watchlist
            .Where(entry => entry.UserId == userId && entry.MovieId == movieId)
            .ExecuteDeleteAsync() > 0;
}
