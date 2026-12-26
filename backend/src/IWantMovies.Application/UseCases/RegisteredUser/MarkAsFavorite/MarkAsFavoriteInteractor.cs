using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public class MarkAsFavoriteInteractor : IMarkAsFavoriteInteractor
{
    private readonly IFavoriteDataGateway _favorites;
    private readonly IMarkAsFavoriteOutputPort _presenter;

    public MarkAsFavoriteInteractor(IFavoriteDataGateway favorites, IMarkAsFavoriteOutputPort presenter)
    {
        _favorites = favorites;
        _presenter = presenter;
    }

    public async Task<MarkAsFavoriteOutput> ExecuteAsync(MarkAsFavoriteInput input)
    {
        var favoriteId = await _favorites.Add(
            new Favorite { UserId = input.UserId, MovieId = input.MovieId, CreatedAt = DateTime.UtcNow });
        return _presenter.Present(favoriteId);
    }
}
