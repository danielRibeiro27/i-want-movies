using System.Globalization;
using System.Security.Claims;
using IWantMovies.Api.Interactors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IWantMovies.Api.Controllers;

// Use cases for signed-in users (UC-001P, UC-008, UC-011..UC-016, UC-019, UC-020).
[ApiController]
[Authorize]
[Route("me")]
public class RegisteredUserController : ControllerBase
{
    private readonly IViewOwnMovieReviewInteractor _viewOwnMovieReviewInteractor;
    private readonly ICreateOrUpdateReviewInteractor _createOrUpdateReviewInteractor;
    private readonly IDeleteReviewInteractor _deleteReviewInteractor;
    private readonly IAddMovieToWatchlistInteractor _addMovieToWatchlistInteractor;
    private readonly IRemoveMovieFromWatchlistInteractor _removeMovieFromWatchlistInteractor;
    private readonly IViewWatchlistInteractor _viewWatchlistInteractor;
    private readonly IMarkAsFavoriteInteractor _markAsFavoriteInteractor;
    private readonly IRemoveFavoriteInteractor _removeFavoriteInteractor;

    public RegisteredUserController(IViewOwnMovieReviewInteractor viewOwnMovieReviewInteractor, ICreateOrUpdateReviewInteractor createOrUpdateReviewInteractor, IDeleteReviewInteractor deleteReviewInteractor, IAddMovieToWatchlistInteractor addMovieToWatchlistInteractor, IRemoveMovieFromWatchlistInteractor removeMovieFromWatchlistInteractor, IViewWatchlistInteractor viewWatchlistInteractor, IMarkAsFavoriteInteractor markAsFavoriteInteractor, IRemoveFavoriteInteractor removeFavoriteInteractor)
    {
        _viewOwnMovieReviewInteractor = viewOwnMovieReviewInteractor;
        _createOrUpdateReviewInteractor = createOrUpdateReviewInteractor;
        _deleteReviewInteractor = deleteReviewInteractor;
        _addMovieToWatchlistInteractor = addMovieToWatchlistInteractor;
        _removeMovieFromWatchlistInteractor = removeMovieFromWatchlistInteractor;
        _viewWatchlistInteractor = viewWatchlistInteractor;
        _markAsFavoriteInteractor = markAsFavoriteInteractor;
        _removeFavoriteInteractor = removeFavoriteInteractor;
    }

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);

    // View Own Movie Review. The review is null when the user has not reviewed the movie.
    [HttpGet("reviews/{movieId:int}")]
    public async Task<IActionResult> ViewOwnMovieReview(int movieId)
    {
        var result = await _viewOwnMovieReviewInteractor.ExecuteAsync(new(UserId, movieId));
        return Ok(new { result });
    }

    // UC-016 Create or Update Review
    [HttpPut("reviews/{movieId:int}")]
    public async Task<IActionResult> CreateOrUpdateReview(int movieId, CreateOrUpdateReviewRequest request)
    {
        var result = await _createOrUpdateReviewInteractor.ExecuteAsync(
            new(UserId, movieId, request.Title, request.Content, request.Rating));
        return result.ReviewId is null ? NotFound() : Ok(new { result });
    }

    // UC-019 Delete Review
    [HttpDelete("reviews/{reviewId:int}")]
    public async Task<IActionResult> DeleteReview(int reviewId)
    {
        var result = await _deleteReviewInteractor.ExecuteAsync(new(UserId, reviewId));
        return result.Success ? NoContent() : NotFound();
    }

    // UC-010 View Watchlist
    [HttpGet("watchlist")]
    public async Task<IActionResult> ViewWatchlist([FromQuery] PaginationParams pagination)
    {
        var result = await _viewWatchlistInteractor.ExecuteAsync(new(UserId, pagination.PageNumber, pagination.PageSize));
        return Ok(new { results = result });
    }

    // UC-011 Add Movie to Watchlist
    [HttpPost("watchlist/{movieId:int}")]
    public async Task<IActionResult> AddMovieToWatchlist(int movieId)
    {
        var result = await _addMovieToWatchlistInteractor.ExecuteAsync(new(UserId, movieId));
        return Ok(new { result });
    }

    // UC-012 Remove Movie from Watchlist
    [HttpDelete("watchlist/{movieId:int}")]
    public async Task<IActionResult> RemoveMovieFromWatchlist(int movieId)
    {
        var result = await _removeMovieFromWatchlistInteractor.ExecuteAsync(new(UserId, movieId));
        return result.Success ? NoContent() : NotFound();
    }

    // UC-020 Mark as Favorite
    [HttpPost("favorites/{movieId:int}")]
    public async Task<IActionResult> MarkAsFavorite(int movieId)
    {
        var result = await _markAsFavoriteInteractor.ExecuteAsync(new(UserId, movieId));
        return Ok(new { result });
    }

    // Remove Favorite
    [HttpDelete("favorites/{movieId:int}")]
    public async Task<IActionResult> RemoveFavorite(int movieId)
    {
        var result = await _removeFavoriteInteractor.ExecuteAsync(new(UserId, movieId));
        return result.Success ? NoContent() : NotFound();
    }
}
