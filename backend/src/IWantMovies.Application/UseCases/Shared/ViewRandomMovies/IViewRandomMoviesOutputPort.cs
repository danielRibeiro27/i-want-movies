using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface IViewRandomMoviesOutputPort
{
    ViewRandomMoviesOutput Present(List<Movie> movies);
}
