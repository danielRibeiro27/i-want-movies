using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface ISearchByIdPresenter
{
    SearchByIdResponse Present(Movie? movie);
}
