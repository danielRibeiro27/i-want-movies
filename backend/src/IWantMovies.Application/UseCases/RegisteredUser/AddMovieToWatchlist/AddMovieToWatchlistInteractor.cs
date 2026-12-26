using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public class AddMovieToWatchlistInteractor : IAddMovieToWatchlistInteractor
{
    private readonly IWatchlistDataGateway _watchlist;
    private readonly IAddMovieToWatchlistOutputPort _presenter;

    public AddMovieToWatchlistInteractor(IWatchlistDataGateway watchlist, IAddMovieToWatchlistOutputPort presenter)
    {
        _watchlist = watchlist;
        _presenter = presenter;
    }

    public async Task<AddMovieToWatchlistOutput> ExecuteAsync(AddMovieToWatchlistInput input)
    {
        var watchlistEntryId = await _watchlist.Add(
            new Watchlist { UserId = input.UserId, MovieId = input.MovieId, AddedAt = DateTime.UtcNow });
        return _presenter.Present(watchlistEntryId);
    }
}
