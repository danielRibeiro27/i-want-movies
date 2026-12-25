using IWantMovies.Api.Interactors;
using IWantMovies.Api.Models;

namespace IWantMovies.Api.Presenters;

public class SearchByTitlePresenter : ISearchByTitlePresenter
{
    public SearchByTitleResponse Present(List<Movie> movies) => new() { Movies = movies, TotalCount = movies.Count };
}
