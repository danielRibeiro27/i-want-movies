using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface IWatchlistDataGateway
{
    Task<(List<Watchlist> Entries, int TotalCount)> GetByUser(int userId, int page, int pageSize);
    Task<int> Add(Watchlist entry);
    Task<bool> Remove(int userId, int movieId);
}
