namespace IWantMovies.Api.Interactors;

public interface IRemoveMovieFromWatchlistInteractor
{
    Task<RemoveMovieFromWatchlistOutput> ExecuteAsync(RemoveMovieFromWatchlistInput input);
}
