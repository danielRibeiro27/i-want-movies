using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Presenters;

public class SearchByOverviewPresenter : ISearchByOverviewPresenter
{
    public SearchByOverviewResponse Present(List<Movie> movies, int totalCount) => new() { Movies = movies, TotalCount = totalCount };
}
