using IWantMovies.Api.Models;

namespace IWantMovies.Api.Infrastructure;

public interface IMovieRepository
{
    Task<List<Movie>> SearchByTitle(string title);
    Task<List<Movie>> SearchByOverview(string overview);
    Task<Movie?> SearchById(string id);
}
