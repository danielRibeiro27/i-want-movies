namespace IWantMovies.Api.Interactors;

public interface ICreateOrUpdateReviewInteractor
{
    Task<CreateOrUpdateReviewOutput> ExecuteAsync(CreateOrUpdateReviewInput input);
}
