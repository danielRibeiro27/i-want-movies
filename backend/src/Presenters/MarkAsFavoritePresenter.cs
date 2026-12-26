using IWantMovies.Api.Interactors;

namespace IWantMovies.Api.Presenters;

public class MarkAsFavoritePresenter : IMarkAsFavoriteOutputPort
{
    public MarkAsFavoriteOutput Present(int favoriteId) => new(favoriteId);
}
