using IWantMovies.Api.Infrastructure;
using IWantMovies.Api.Interactors;
using IWantMovies.Api.Presenters;
using IWantMovies.Domain.Entities;
using Moq;

namespace IWantMovies.Application.Tests;

[TestClass]
public class RegisteredUserTests
{
    [TestMethod]
    public async Task CreateOrUpdateReview_ValidReview_ReturnsReviewId()
    {
        var movies = new Mock<IMovieRepository>();
        var reviews = new Mock<IReviewDataGateway>();
        movies.Setup(m => m.SearchById("603")).ReturnsAsync(new Movie { Id = 603, Title = "The Matrix", Genres = "", Overview = "" });
        reviews.Setup(r => r.CreateOrUpdate(It.IsAny<Review>(), It.IsAny<Rating>())).ReturnsAsync(7);

        var interactor = new CreateOrUpdateReviewInteractor(movies.Object, reviews.Object, new CreateOrUpdateReviewPresenter());
        var result = await interactor.ExecuteAsync(new(1, 603, "Title", "Content", 9));

        Assert.AreEqual(7, result.ReviewId);
    }

    [TestMethod]
    [DataRow("", "Content", 9)]
    [DataRow("Title", "", 9)]
    [DataRow("Title", "Content", 0)]
    [DataRow("Title", "Content", 11)]
    public async Task CreateOrUpdateReview_InvalidInput_ThrowsArgumentException(string title, string content, int rating)
    {
        var interactor = new CreateOrUpdateReviewInteractor(
            new Mock<IMovieRepository>().Object, new Mock<IReviewDataGateway>().Object, new CreateOrUpdateReviewPresenter());

        await Assert.ThrowsAsync<ArgumentException>(() => interactor.ExecuteAsync(new(1, 603, title, content, rating)));
    }

    [TestMethod]
    public async Task CreateOrUpdateReview_UnknownMovie_ReturnsNoReviewId()
    {
        var movies = new Mock<IMovieRepository>();
        movies.Setup(m => m.SearchById(It.IsAny<string>())).ReturnsAsync((Movie?)null);

        var interactor = new CreateOrUpdateReviewInteractor(movies.Object, new Mock<IReviewDataGateway>().Object, new CreateOrUpdateReviewPresenter());
        var result = await interactor.ExecuteAsync(new(1, 999, "Title", "Content", 9));

        Assert.IsNull(result.ReviewId);
    }

    [TestMethod]
    public async Task DeleteReview_SomeoneElsesReview_ReturnsFalse()
    {
        var reviews = new Mock<IReviewDataGateway>();
        reviews.Setup(r => r.Delete(1, 7)).ReturnsAsync(false);

        var interactor = new DeleteReviewInteractor(reviews.Object, new DeleteReviewPresenter());
        var result = await interactor.ExecuteAsync(new(1, 7));

        Assert.IsFalse(result.Success);
    }
}
