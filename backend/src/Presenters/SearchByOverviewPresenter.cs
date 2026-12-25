using IWantMovies.Api.Interactors;
using IWantMovies.Api.Models;

namespace IWantMovies.Api.Presenters;

public class SearchByOverviewPresenter : ISearchByOverviewPresenter
{
    public SearchByOverviewResponse Present(List<Movie> movies) => new() { Movies = movies, TotalCount = movies.Count };
}
