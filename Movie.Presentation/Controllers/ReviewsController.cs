using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Movie.Core.Dtos;
using Movie.Core.Paging;
using Movie.Service.Contracts;

namespace Movie.Presentation.Controllers;

/// <summary>
/// Manages movie reviews.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ReviewsController(IServiceManager serviceManager, ILogger<ReviewsController> logger) : ControllerBase
{
    private readonly IServiceManager _serviceManager = serviceManager;
	private readonly ILogger<ReviewsController> _logger = logger;

	/// <summary>
	/// Gets a paged list of all reviews.
	/// </summary>
	/// <param name="paging">Page number and page size.</param>
	/// <response code="200">The reviews were returned.</response>
	[HttpGet]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReview([FromQuery] PagingParameters paging)
    {
		_logger.LogDebug("Fetching reviews, page {Page} with page size {PageSize}", paging.Page, paging.PageSize);

		var reviewDtos = await _serviceManager.ReviewService.GetReviewsAsync(paging);

		return Ok(reviewDtos);
	}

	/// <summary>
	/// Gets a single review.
	/// </summary>
	/// <param name="id">The id of the review.</param>
	/// <response code="200">The review was returned.</response>
	/// <response code="404">No review with that id exists.</response>
	[HttpGet("{id}")]
    public async Task<ActionResult<ReviewDto>> GetReview(int id)
    {
		_logger.LogDebug("Fetching review {ReviewId}", id);

		var reviewDto = await _serviceManager.ReviewService.GetReviewByIdAsync(id);

        return reviewDto;
    }

	/// <summary>
	/// Updates a review.
	/// </summary>
	/// <param name="id">The id of the review to update.</param>
	/// <param name="reviewUpdateDto">The new values for the review.</param>
	/// <response code="204">The review was updated.</response>
	/// <response code="400">Validation failed.</response>
	/// <response code="404">No review with that id exists.</response>
	[HttpPut("{id}")]
    public async Task<IActionResult> PutReview(int id, ReviewUpdateDto reviewUpdateDto)
    {
		_logger.LogDebug("Updating review {ReviewId}", id);

		await _serviceManager.ReviewService.UpdateReviewAsync(id, reviewUpdateDto);
        
        return NoContent();
    }

	/// <summary>
	/// Deletes a review.
	/// </summary>
	/// <param name="id">The id of the review to delete.</param>
	/// <response code="204">The review was deleted.</response>
	/// <response code="404">No review with that id exists.</response>
	[HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
		_logger.LogDebug("Deleting review {ReviewId}", id);

		await _serviceManager.ReviewService.DeleteReviewAsync(id);

		return NoContent();
	}

	/// <summary>
	/// Gets a paged list of the reviews for a movie.
	/// </summary>
	/// <param name="movieId">The id of the movie.</param>
	/// <param name="paging">Page number and page size.</param>
	/// <response code="200">The reviews were returned.</response>
	/// <response code="404">No movie with that id exists.</response>
	[HttpGet("~/api/v{version:apiVersion}/movies/{movieId}/reviews")]
	public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviewsForMovie(int movieId, [FromQuery] PagingParameters paging)
    {
		_logger.LogDebug("Fetching reviews for movie {MovieId}, page {Page} with page size {PageSize}", movieId, paging.Page, paging.PageSize);
		var reviewDtos = await _serviceManager.ReviewService.GetReviewsForMovieAsync(movieId, paging);

		return Ok(reviewDtos);
    }

	/// <summary>
	/// Adds a review to a movie.
	/// </summary>
	/// <remarks>
	/// A movie can have at most 10 reviews, or at most 5 if it is more than 20 years old.
	/// </remarks>
	/// <param name="movieId">The id of the movie to review.</param>
	/// <param name="reviewCreateDto">The review to add.</param>
	/// <response code="201">The review was added.</response>
	/// <response code="400">Validation failed or the movie has reached its review limit.</response>
	/// <response code="404">No movie with that id exists.</response>
	[HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/reviews")]
	public async Task<ActionResult<ReviewDto>> PostReviewToMovie(int movieId, ReviewCreateDto reviewCreateDto)
    {
		_logger.LogDebug("Adding a review with rating {Rating} to movie {MovieId}", reviewCreateDto.Rating, movieId);

		var reviewDto = await _serviceManager.ReviewService.CreateReviewForMovieAsync(movieId, reviewCreateDto);

        return CreatedAtAction(nameof(GetReview), new { id = reviewDto.Id }, reviewDto);
	}
}
