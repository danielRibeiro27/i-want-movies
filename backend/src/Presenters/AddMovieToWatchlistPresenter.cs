using IWantMovies.Api.Interactors;

namespace IWantMovies.Api.Presenters;

public class AddMovieToWatchlistPresenter : IAddMovieToWatchlistOutputPort
{
    public AddMovieToWatchlistOutput Present(int watchlistEntryId) => new(watchlistEntryId);
}
