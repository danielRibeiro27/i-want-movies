using IWantMovies.Api.Models;

namespace IWantMovies.Api.Interactors;

public interface ISearchByTitlePresenter
{
    SearchByTitleResponse Present(List<Movie> movies, int totalCount);
}
