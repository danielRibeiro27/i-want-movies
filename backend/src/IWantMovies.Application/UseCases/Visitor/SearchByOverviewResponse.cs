using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public class SearchByOverviewResponse
{
    public required List<Movie> Movies { get; set; }
    public required int TotalCount { get; set; }
}
