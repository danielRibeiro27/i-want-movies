using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Interactors;

public class SearchByIdResponse
{
    public required Movie? Movie { get; set; }
}
