namespace IWantMovies.Api.Interactors;

public interface IRemoveMovieFromWatchlistOutputPort
{
    RemoveMovieFromWatchlistOutput Present(bool success);
}
