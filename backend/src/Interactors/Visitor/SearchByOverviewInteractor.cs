using IWantMovies.Api.Infrastructure;
using IWantMovies.Api.Models;

namespace IWantMovies.Api.Interactors;

public class SearchByOverviewInteractor : ISearchByOverviewInteractor
{
    private readonly IMovieRepository _repository;
    private readonly ISearchByOverviewPresenter _presenter;

    public SearchByOverviewInteractor(IMovieRepository repository, ISearchByOverviewPresenter presenter)
    {
        _repository = repository;
        _presenter = presenter;
    }

    public async Task<SearchByOverviewResponse> ExecuteAsync(string overview)
    {
        if (string.IsNullOrEmpty(overview))
            throw new ArgumentNullException(nameof(overview));

        List<Movie> results = await _repository.SearchByOverview(overview);
        return _presenter.Present(results);
    }
}          