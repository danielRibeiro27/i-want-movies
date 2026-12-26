namespace IWantMovies.Api.Interactors;

public interface ICreateOrUpdateReviewOutputPort
{
    CreateOrUpdateReviewOutput Present(int? reviewId);
}
