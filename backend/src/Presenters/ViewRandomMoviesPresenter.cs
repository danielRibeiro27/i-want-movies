using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Presenters;

public class ViewRandomMoviesPresenter : IViewRandomMoviesOutputPort
{
    public ViewRandomMoviesOutput Present(List<Movie> movies) => new(movies);
}
