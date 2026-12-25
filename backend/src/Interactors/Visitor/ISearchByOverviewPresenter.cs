using IWantMovies.Api.Models;

namespace IWantMovies.Api.Interactors;

public interface ISearchByOverviewPresenter
{
    SearchByOverviewResponse Present(List<Movie> movies, int totalCount);
}
