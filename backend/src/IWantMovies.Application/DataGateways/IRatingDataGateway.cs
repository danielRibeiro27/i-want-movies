using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public interface IRatingDataGateway
{
    Task<List<Rating>> GetByMovieAndUsers(int movieId, IReadOnlyCollection<int> userIds);
}
