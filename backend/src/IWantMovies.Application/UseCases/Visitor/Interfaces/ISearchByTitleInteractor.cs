namespace IWantMovies.Api.Interactors;

public interface ISearchByTitleInteractor
{
    Task<SearchByTitleResponse> ExecuteAsync(string title, int pageNumber, int pageSize);
}
