using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Presenters;

public class ViewWatchlistPresenter : IViewWatchlistOutputPort
{
    public ViewWatchlistOutput Present(List<Movie> movies, int totalCount) => new(movies, totalCount);
}
