namespace IWantMovies.Api.Interactors;

public interface IMarkAsFavoriteInteractor
{
    Task<MarkAsFavoriteOutput> ExecuteAsync(MarkAsFavoriteInput input);
}
