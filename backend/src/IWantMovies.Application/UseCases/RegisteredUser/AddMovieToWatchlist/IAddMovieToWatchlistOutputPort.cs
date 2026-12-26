namespace IWantMovies.Api.Interactors;

public interface IAddMovieToWatchlistOutputPort
{
    AddMovieToWatchlistOutput Present(int watchlistEntryId);
}
