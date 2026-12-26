using IWantMovies.Api.Interactors;
using IWantMovies.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IWantMovies.Api.Infrastructure;

public class FavoriteDataGateway(AppDbContext database) : IFavoriteDataGateway
{
    public async Task<int> Add(Favorite favorite)
    {
        database.Favorites.Add(favorite);
        await database.SaveChangesAsync();
        return favorite.Id;
    }

    public async Task<bool> Remove(int userId, int movieId) =>
        await database.Favorites
            .Where(favorite => favorite.UserId == userId && favorite.MovieId == movieId)
            .ExecuteDeleteAsync() > 0;
}
