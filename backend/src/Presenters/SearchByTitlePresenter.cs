using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Presenters;

public class SearchByTitlePresenter : ISearchByTitlePresenter
{
    public SearchByTitleResponse Present(List<Movie> movies, int totalCount) => new() { Movies = movies, TotalCount = totalCount };
}
