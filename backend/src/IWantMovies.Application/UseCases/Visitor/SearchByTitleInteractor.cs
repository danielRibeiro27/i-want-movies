using IWantMovies.Api.Infrastructure;

namespace IWantMovies.Api.Interactors;

public class SearchByTitleInteractor : ISearchByTitleInteractor
{
    private readonly IMovieRepository _repository;
    private readonly ISearchByTitlePresenter _presenter;

    public SearchByTitleInteractor(IMovieRepository repository, ISearchByTitlePresenter presenter)
    {
        _repository = repository;
        _presenter = presenter;
    }

    public async Task<SearchByTitleResponse> ExecuteAsync(string title, int pageNumber, int pageSize)
    {
        if (string.IsNullOrEmpty(title))
            throw new ArgumentNullException(nameof(title));

        var (movies, totalCount) = await _repository.SearchByTitle(title, pageNumber, pageSize);

        if(movies == null)
            throw new InvalidOperationException("Repository returned null movies list.");

        return _presenter.Present(movies, totalCount);
    }
}
