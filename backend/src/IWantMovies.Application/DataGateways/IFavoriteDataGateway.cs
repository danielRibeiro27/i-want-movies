using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface IFavoriteDataGateway
{
    Task<int> Add(Favorite favorite);
    Task<bool> Remove(int userId, int movieId);
}
