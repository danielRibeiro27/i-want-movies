namespace IWantMovies.Api.Interactors;

public class RemoveMovieFromWatchlistInteractor : IRemoveMovieFromWatchlistInteractor
{
    private readonly IWatchlistDataGateway _watchlist;
    private readonly IRemoveMovieFromWatchlistOutputPort _presenter;

    public RemoveMovieFromWatchlistInteractor(IWatchlistDataGateway watchlist, IRemoveMovieFromWatchlistOutputPort presenter)
    {
        _watchlist = watchlist;
        _presenter = presenter;
    }

    public async Task<RemoveMovieFromWatchlistOutput> ExecuteAsync(RemoveMovieFromWatchlistInput input)
    {
        return _presenter.Present(await _watchlist.Remove(input.UserId, input.MovieId));
    }
}
