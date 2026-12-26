namespace IWantMovies.Api.Interactors;

public class RemoveFavoriteInteractor : IRemoveFavoriteInteractor
{
    private readonly IFavoriteDataGateway _favorites;
    private readonly IRemoveFavoriteOutputPort _presenter;

    public RemoveFavoriteInteractor(IFavoriteDataGateway favorites, IRemoveFavoriteOutputPort presenter)
    {
        _favorites = favorites;
        _presenter = presenter;
    }

    public async Task<RemoveFavoriteOutput> ExecuteAsync(RemoveFavoriteInput input)
    {
        return _presenter.Present(await _favorites.Remove(input.UserId, input.MovieId));
    }
}
