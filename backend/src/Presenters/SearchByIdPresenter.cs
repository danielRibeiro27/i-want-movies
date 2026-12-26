using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Presenters;

public class SearchByIdPresenter : ISearchByIdPresenter
{
    public SearchByIdResponse Present(Movie? movie) => new() { Movie = movie };
}
