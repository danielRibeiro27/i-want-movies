using IWantMovies.Api.Interactors;

namespace IWantMovies.Api.Presenters;

public class CreateOrUpdateReviewPresenter : ICreateOrUpdateReviewOutputPort
{
    public CreateOrUpdateReviewOutput Present(int? reviewId) => new(reviewId);
}
