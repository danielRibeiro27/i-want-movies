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

        repository.Setup(r => r.SearchByOverview("hacker")).ReturnsAsync(movies);
        presenter.Setup(p => p.Present(movies))
            .Returns(new SearchByOverviewResponse { Movies = movies, TotalCount = movies.Count });

        var interactor = new SearchByOverviewInteractor(repository.Object, presenter.Object);
        var result = await interactor.ExecuteAsync("hacker");

        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task SearchByOverview_NullOverview_ThrowsArgumentException()
    {
        var repository = new Mock<IMovieRepository>();
        var presenter = new Mock<ISearchByOverviewPresenter>();
        var interactor = new SearchByOverviewInteractor(repository.Object, presenter.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => interactor.ExecuteAsync(null!));
    }

    [TestMethod]
    public async Task SearchByOverview_EmptyOverview_ThrowsArgumentException()
    {
        var repository = new Mock<IMovieRepository>();
        var presenter = new Mock<ISearchByOverviewPresenter>();
        var interactor = new SearchByOverviewInteractor(repository.Object, presenter.Object);

        await Assert.ThrowsAsync<ArgumentException>(() => interactor.ExecuteAsync(string.Empty));
    }
}
