namespace IWantMovies.Api.Interactors;

public interface IAddMovieToWatchlistInteractor
{
    Task<AddMovieToWatchlistOutput> ExecuteAsync(AddMovieToWatchlistInput input);
}
