using IWantMovies.Api.Interactors;
using IWantMovies.Api.Models;

namespace IWantMovies.Api.Presenters;

public class SearchByIdPresenter : ISearchByIdPresenter
{
    public SearchByIdResponse Present(Movie? movie) => new() { Movie = movie };
}
