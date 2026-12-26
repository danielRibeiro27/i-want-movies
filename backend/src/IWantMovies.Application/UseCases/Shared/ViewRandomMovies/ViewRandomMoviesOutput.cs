using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public record ViewRandomMoviesOutput(List<Movie> Movies);
