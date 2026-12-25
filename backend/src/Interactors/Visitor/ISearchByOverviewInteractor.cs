namespace IWantMovies.Api.Interactors;

public interface ISearchByOverviewInteractor
{
    Task<SearchByOverviewResponse> ExecuteAsync(string overview);
}
