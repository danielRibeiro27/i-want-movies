using IWantMovies.Api.Models;

namespace IWantMovies.Api.Interactors;

public class SearchByIdResponse
{
    public required Movie? Movie { get; set; }
}
