namespace IWantMovies.Api.Interactors;

public interface IViewWatchlistInteractor
{
    Task<ViewWatchlistOutput> ExecuteAsync(ViewWatchlistInput input);
}
