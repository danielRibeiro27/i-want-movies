namespace IWantMovies.Api.Interactors;

public interface IMarkAsFavoriteOutputPort
{
    MarkAsFavoriteOutput Present(int favoriteId);
}
