namespace IWantMovies.Api.Interactors;

public interface ISearchByIdInteractor
{
    Task<SearchByIdResponse> ExecuteAsync(string id);
}
