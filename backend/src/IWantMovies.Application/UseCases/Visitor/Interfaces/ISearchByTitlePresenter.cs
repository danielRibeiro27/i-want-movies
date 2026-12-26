using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface ISearchByTitlePresenter
{
    SearchByTitleResponse Present(List<Movie> movies, int totalCount);
}
