using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movie.Core.Dtos;
using Movie.Core.Paging;
using Movie.Service.Contracts;

[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ReviewsController(IServiceManager serviceManager) : ControllerBase
{
    private readonly IServiceManager _serviceManager = serviceManager;

	// GET: api/Reviews
	[HttpGet]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReview([FromQuery] PagingParameters paging)
    {
        var reviewDtos = await _serviceManager.ReviewService.GetReviewsAsync(paging);

		return Ok(reviewDtos);
	}

    // GET: api/Reviews/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReviewDto>> GetReview(int id)
    {
        var reviewDto = await _serviceManager.ReviewService.GetReviewByIdAsync(id);

        return reviewDto;
    }

    // PUT: api/Reviews/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReview(int id, ReviewUpdateDto reviewUpdateDto)
    {
        await _serviceManager.ReviewService.UpdateReviewAsync(id, reviewUpdateDto);
        
        return NoContent();
    }

    // DELETE: api/Reviews/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        await _serviceManager.ReviewService.DeleteReviewAsync(id);

		return NoContent();
	}

    // GET /api/movies/{movieId}/reviews
    [HttpGet("~/api/movies/{movieId}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviewsForMovie(int movieId, [FromQuery] PagingParameters paging)
    {
        var reviewDtos = await _serviceManager.ReviewService.GetReviewsForMovieAsync(movieId, paging);

		return Ok(reviewDtos);
    }

    // POST /api/movies/{movieId}/reviews
    [HttpPost("~/api/movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReviewToMovie(int movieId, ReviewCreateDto reviewCreateDto)
    {
        var reviewDto = await _serviceManager.ReviewService.CreateReviewForMovieAsync(movieId, reviewCreateDto);

        return CreatedAtAction(nameof(GetReview), new { id = reviewDto.Id }, reviewDto);
	}
}
