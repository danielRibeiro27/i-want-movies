using IWantMovies.Api.Interactors;

namespace IWantMovies.Api.Presenters;

public class RemoveFavoritePresenter : IRemoveFavoriteOutputPort
{
    public RemoveFavoriteOutput Present(bool success) => new(success);
}
