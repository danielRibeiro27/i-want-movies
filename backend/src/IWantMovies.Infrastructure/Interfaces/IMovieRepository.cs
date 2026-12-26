using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Infrastructure;

public interface IMovieRepository
{
    Task<(List<Movie> Movies, int TotalCount)> SearchByTitle(string title, int pageNumber, int pageSize);
    Task<(List<Movie> Movies, int TotalCount)> SearchByOverview(string overview, int pageNumber, int pageSize);
    Task<Movie?> SearchById(string id);
    Task<List<Movie>> GetRandom(int count);
}
