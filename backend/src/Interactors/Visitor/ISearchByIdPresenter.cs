using IWantMovies.Api.Models;

namespace IWantMovies.Api.Interactors;

public interface ISearchByIdPresenter
{
    SearchByIdResponse Present(Movie? movie);
}
