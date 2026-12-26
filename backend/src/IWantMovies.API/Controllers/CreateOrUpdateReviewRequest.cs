using System.ComponentModel.DataAnnotations;
using IWantMovies.Domain.Entities;

namespace IWantMovies.Api.Controllers;

public record CreateOrUpdateReviewRequest(
    [Required, MaxLength(Review.MaxTitleLength)] string Title,
    [Required, MaxLength(Review.MaxContentLength)] string Content,
    [Range(Rating.MinValue, Rating.MaxValue)] int Rating);
