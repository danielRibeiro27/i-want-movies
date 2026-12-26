using System.Diagnostics;
using IWantMovies.Api.Infrastructure;
using IWantMovies.Api.Interactors;
using Microsoft.AspNetCore.Mvc;

namespace IWantMovies.Api.Controllers;

[ApiController]
[Route("movies")]
public class VisitorController : ControllerBase
{
    private readonly ISearchByTitleInteractor searchByTitleInteractor;
    private readonly ISearchByOverviewInteractor searchByOverviewInteractor;
    private readonly ISearchByIdInteractor searchByIdInteractor;
    private readonly IViewMovieReviewsInteractor viewMovieReviewsInteractor;
    private readonly IViewRandomMoviesInteractor viewRandomMoviesInteractor;
    private readonly IExecutionLogger _executionLogger;

    public VisitorController(ISearchByTitleInteractor searchByTitleInteractor, ISearchByOverviewInteractor searchByOverviewInteractor, ISearchByIdInteractor searchByIdInteractor, IViewMovieReviewsInteractor viewMovieReviewsInteractor, IViewRandomMoviesInteractor viewRandomMoviesInteractor, IExecutionLogger executionLogger)
    {
        this.searchByTitleInteractor = searchByTitleInteractor;
        this.searchByOverviewInteractor = searchByOverviewInteractor;
        this.searchByIdInteractor = searchByIdInteractor;
        this.viewMovieReviewsInteractor = viewMovieReviewsInteractor;
        this.viewRandomMoviesInteractor = viewRandomMoviesInteractor;
        _executionLogger = executionLogger;
    }

    // UC-002 Search Movies by Filter
    [HttpGet("search/title")]
    public async Task<IActionResult> SearchByTitle([FromQuery] string title, [FromQuery] PaginationParams pagination)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var results = await searchByTitleInteractor.ExecuteAsync(title, pagination.PageNumber, pagination.PageSize);
            return Ok(new { results });
        }
        finally
        {
            stopwatch.Stop();
            _executionLogger.Log("movie-search", stopwatch.Elapsed);
        }
    }

    // UC-002 Search Movies by Filter
    [HttpGet("search/overview")]
    public async Task<IActionResult> SearchByOverview([FromQuery] string overview, [FromQuery] PaginationParams pagination)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            SearchByOverviewResponse results = (await searchByOverviewInteractor.ExecuteAsync(overview, pagination.PageNumber, pagination.PageSize));
            return Ok(new { results });
        }
        finally
        {
            stopwatch.Stop();
            _executionLogger.Log("movie-search-overview", stopwatch.Elapsed);
        }
    }

    // UC-004 View Movie Details
    [HttpGet("search/id")]
    public async Task<IActionResult> SearchById([FromQuery] string id)
    {
        var result = await searchByIdInteractor.ExecuteAsync(id);
        return Ok(new { result });
    }

    // UC-005 View Movie Reviews
    [HttpGet("{movieId:int}/reviews")]
    public async Task<IActionResult> ViewMovieReviews(int movieId, [FromQuery] PaginationParams pagination)
    {
        var results = await viewMovieReviewsInteractor.ExecuteAsync(new(movieId, pagination.PageNumber, pagination.PageSize));
        return results is null ? NotFound() : Ok(new { results });
    }

    // View Random Movies (homepage)
    [HttpGet("random")]
    public async Task<IActionResult> ViewRandomMovies([FromQuery] int count)
    {
        var results = await viewRandomMoviesInteractor.ExecuteAsync(new(count));
        return Ok(new { results });
    }
}
