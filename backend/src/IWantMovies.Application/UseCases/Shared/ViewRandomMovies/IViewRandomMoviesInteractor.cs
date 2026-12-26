namespace IWantMovies.Api.Interactors;

public interface IViewRandomMoviesInteractor
{
    Task<ViewRandomMoviesOutput> ExecuteAsync(ViewRandomMoviesInput input);
}
