using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface ISearchByOverviewPresenter
{
    SearchByOverviewResponse Present(List<Movie> movies, int totalCount);
}
