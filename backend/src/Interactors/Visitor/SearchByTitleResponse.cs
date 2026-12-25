using IWantMovies.Api.Models;

namespace IWantMovies.Api.Interactors;

public class SearchByTitleResponse
{
    public required List<Movie> Movies { get; set; }
    public required int TotalCount { get; set; }
}
