namespace IWantMovies.Api.Interactors;

public interface IRemoveFavoriteOutputPort
{
    RemoveFavoriteOutput Present(bool success);
}
