using IWantMovies.Api.Infrastructure;
using IWantMovies.Api.Models;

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

    public async Task<SearchByTitleResponse> ExecuteAsync(string title)
    {
        if (string.IsNullOrEmpty(title))
            throw new ArgumentNullException(nameof(title));

        List<Movie> results = await _repository.SearchByTitle(title);
        return _presenter.Present(results);
    }
}
