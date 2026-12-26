namespace IWantMovies.Api.Interactors;

public interface IRemoveFavoriteInteractor
{
    Task<RemoveFavoriteOutput> ExecuteAsync(RemoveFavoriteInput input);
}
