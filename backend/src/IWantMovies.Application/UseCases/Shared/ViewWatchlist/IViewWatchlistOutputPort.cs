using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface IViewWatchlistOutputPort
{
    ViewWatchlistOutput Present(List<Movie> movies, int totalCount);
}
