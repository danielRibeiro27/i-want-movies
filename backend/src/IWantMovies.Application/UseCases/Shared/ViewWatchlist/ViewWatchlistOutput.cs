using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public record ViewWatchlistOutput(List<Movie> Movies, int TotalCount);
