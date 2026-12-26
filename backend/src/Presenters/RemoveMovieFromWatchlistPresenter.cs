using IWantMovies.Api.Interactors;

namespace IWantMovies.Api.Presenters;

public class RemoveMovieFromWatchlistPresenter : IRemoveMovieFromWatchlistOutputPort
{
    public RemoveMovieFromWatchlistOutput Present(bool success) => new(success);
}
