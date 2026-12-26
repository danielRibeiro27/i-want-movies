using System.Globalization;
using IWantMovies.Api.Infrastructure;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public class ViewWatchlistInteractor : IViewWatchlistInteractor
{
    private readonly IWatchlistDataGateway _watchlist;
    private readonly IMovieRepository _movies;
    private readonly IViewWatchlistOutputPort _presenter;

    public ViewWatchlistInteractor(IWatchlistDataGateway watchlist, IMovieRepository movies, IViewWatchlistOutputPort presenter)
    {
        _watchlist = watchlist;
        _movies = movies;
        _presenter = presenter;
    }

    public async Task<ViewWatchlistOutput> ExecuteAsync(ViewWatchlistInput input)
    {
        var (entries, totalCount) = await _watchlist.GetByUser(input.UserId, input.Page, input.PageSize);

        var movies = new List<Movie>();
        foreach (var entry in entries)
        {
            var movie = await _movies.SearchById(entry.MovieId.ToString(CultureInfo.InvariantCulture));
            if (movie is not null)
                movies.Add(movie);
        }

        return _presenter.Present(movies, totalCount);
    }
}
