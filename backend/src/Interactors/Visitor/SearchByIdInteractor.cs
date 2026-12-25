using IWantMovies.Api.Infrastructure;
using IWantMovies.Api.Models;

namespace IWantMovies.Api.Interactors;

public class SearchByIdInteractor : ISearchByIdInteractor
{
    private readonly IMovieRepository _repository;
    private readonly ISearchByIdPresenter _presenter;

    public SearchByIdInteractor(IMovieRepository repository, ISearchByIdPresenter presenter)
    {
        _repository = repository;
        _presenter = presenter;
    }

    public async Task<SearchByIdResponse> ExecuteAsync(string id)
    {
        if (string.IsNullOrEmpty(id))
            throw new ArgumentNullException(nameof(id));

        Movie? result = await _repository.SearchById(id);
        return _presenter.Present(result);
    }
}
