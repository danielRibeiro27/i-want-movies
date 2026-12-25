using IWantMovies.Api.Infrastructure;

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

    public async Task<SearchByOverviewResponse> ExecuteAsync(string overview, int pageNumber, int pageSize)
    {
        if (string.IsNullOrEmpty(overview))
            throw new ArgumentNullException(nameof(overview));

        var (movies, totalCount) = await _repository.SearchByOverview(overview, pageNumber, pageSize);
        return _presenter.Present(movies, totalCount);
    }
}          