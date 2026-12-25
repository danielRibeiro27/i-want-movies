using IWantMovies.Api.Infrastructure;
using IWantMovies.Api.Interactors;
using IWantMovies.Api.Models;
using Moq;

namespace IWantMovies.Application.Tests;

[TestClass]
public class SharedTests
{
    [TestMethod]
    public async Task SearchByOverview_ValidOverview_ReturnsValue()
    {
        var movies = new List<Movie>();
        var repository = new Mock<IMovieRepository>();
        var presenter = new Mock<ISearchByOverviewPresenter>();

        repository.Setup(r => r.SearchByOverview("hacker", 1, 10)).ReturnsAsync((movies, movies.Count));
        presenter.Setup(p => p.Present(movies, movies.Count))
            .Returns(new SearchByOverviewResponse { Movies = movies, TotalCount = movies.Count });

        var interactor = new SearchByOverviewInteractor(repository.Object, presenter.Object);
        var result = await interactor.ExecuteAsync("hacker", 1, 10);

        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task SearchByOverview_NullOverview_ThrowsArgumentException()
    {
        var repository = new Mock<IMovieRepository>();
        var presenter = new Mock<ISearchByOverviewPresenter>();
        var interactor = new SearchByOverviewInteractor(repository.Object, presenter.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => interactor.ExecuteAsync(null!, 1, 10));
    }

    [TestMethod]
    public async Task SearchByOverview_EmptyOverview_ThrowsArgumentException()
    {
        var repository = new Mock<IMovieRepository>();
        var presenter = new Mock<ISearchByOverviewPresenter>();
        var interactor = new SearchByOverviewInteractor(repository.Object, presenter.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => interactor.ExecuteAsync(string.Empty, 1, 10));
    }
}
