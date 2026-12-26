using IWantMovies.Api.Infrastructure;

namespace IWantMovies.Api.Interactors;

public class ViewRandomMoviesInteractor : IViewRandomMoviesInteractor
{
    private readonly IMovieRepository _movies;
    private readonly IViewRandomMoviesOutputPort _presenter;

    public ViewRandomMoviesInteractor(IMovieRepository movies, IViewRandomMoviesOutputPort presenter)
    {
        _movies = movies;
        _presenter = presenter;
    }

    public async Task<ViewRandomMoviesOutput> ExecuteAsync(ViewRandomMoviesInput input) =>
        _presenter.Present(await _movies.GetRandom(input.Count));
}
