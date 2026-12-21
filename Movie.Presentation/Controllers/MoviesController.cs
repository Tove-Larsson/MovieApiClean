using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Movie.Core.Dtos;
using Movie.Core.Paging;
using Movie.Service.Contracts;

namespace Movie.Presentation.Controllers;

/// <summary>
/// Manages movies: listing, details, create, update, partial update and delete.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class MoviesController(IServiceManager serviceManager, ILogger<MoviesController> logger) : ControllerBase
{
    private readonly IServiceManager _serviceManager = serviceManager;
	private readonly ILogger<MoviesController> _logger = logger;

	/// <summary>
	/// Gets a paged list of movies.
	/// </summary>
	/// <remarks>
	/// Optionally filter by genre name and release year, for example
	/// <c>?genre=Fantasy&amp;year=2001</c>. The page size defaults to 10 and is at most 100.
	/// </remarks>
	/// <param name="paging">Page number and page size.</param>
	/// <param name="genre">Part of the genre name to filter on.</param>
	/// <param name="year">Release year to filter on.</param>
	/// <returns>A paged list of movies with paging metadata.</returns>
	/// <response code="200">The movies were returned.</response>
	[HttpGet]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovie([FromQuery] PagingParameters paging, string? genre, int? year)
    {
		_logger.LogDebug("Fetching movies, page {Page}, page size {PageSize}, genre {Genre}, year {Year}", paging.Page, paging.PageSize, genre, year);

		var pagedMovies = await _serviceManager.MovieService.GetMoviesAsync(paging, genre, year);

		return Ok(pagedMovies);
	}



	/// <summary>
	/// Gets a single movie (API v1).
	/// </summary>
	/// <param name="id">The id of the movie.</param>
	/// <returns>The movie with its genre name.</returns>
	/// <response code="200">The movie was returned.</response>
	/// <response code="404">No movie with that id exists.</response>
	[HttpGet("{id}")]
	[MapToApiVersion("1.0")]
	public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
		_logger.LogDebug("Fetching movie {MovieId} (API v1)", id);

		var movieDto = await _serviceManager.MovieService.GetMovieByIdAsync(id);

        return movieDto;
    }

	/// <summary>
	/// Gets a single movie (API v2).
	/// </summary>
	/// <remarks>
	/// Same as v1, but the response also contains <c>durationText</c>,
	/// for example "2h 58min".
	/// </remarks>
	/// <param name="id">The id of the movie.</param>
	/// <returns>The movie with its genre name and the duration as text.</returns>
	/// <response code="200">The movie was returned.</response>
	/// <response code="404">No movie with that id exists.</response>
	[HttpGet("{id}")]
	[MapToApiVersion("2.0")]
	public async Task<ActionResult<MovieDtoV2>> GetMovieV2(int id)
	{
		_logger.LogDebug("Fetching movie {MovieId} (API v2)", id);

		var movie = await _serviceManager.MovieService.GetMovieByIdAsync(id);

		var movieDtoV2 = new MovieDtoV2
		{
			Id = movie.Id,
			Title = movie.Title,
			Year = movie.Year,
			Genre = movie.Genre,
			Duration = movie.Duration,
			DurationText = $"{movie.Duration / 60}h {movie.Duration % 60}min"
		};

		return movieDtoV2;
	}

	/// <summary>
	/// Gets a movie with its details, actors and reviews.
	/// </summary>
	/// <param name="id">The id of the movie.</param>
	/// <returns>The movie including synopsis, language, budget, actors and reviews.</returns>
	/// <response code="200">The movie details were returned.</response>
	/// <response code="404">No movie with that id exists.</response>
	[HttpGet("{id}/details")]
	public async Task<ActionResult<MovieDetailDto>> GetDetails(int id)
    {
		_logger.LogDebug("Fetching details for movie {MovieId}", id);

		var movieDetailDto = await _serviceManager.MovieService.GetMovieDetailsAsync(id);

        return movieDetailDto;
    }

	/// <summary>
	/// Updates a movie.
	/// </summary>
	/// <remarks>
	/// The genre must exist and the title must be unique. If the new genre is
	/// Documentary, the movie must not have more than 10 actors or a budget over 1,000,000.
	/// </remarks>
	/// <param name="id">The id of the movie to update.</param>
	/// <param name="updateMovieDto">The new values for the movie.</param>
	/// <response code="204">The movie was updated.</response>
	/// <response code="400">Validation failed, the genre does not exist or the documentary rule was broken.</response>
	/// <response code="404">No movie with that id exists.</response>
	/// <response code="409">Another movie already has that title.</response>
	[HttpPut("{id}")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> PutMovie(int id, MovieUpdateDto updateMovieDto)
    {
		_logger.LogDebug("Updating movie {MovieId}", id);

		await _serviceManager.MovieService.UpdateMovieAsync(id, updateMovieDto);

        return NoContent();
    }

	/// <summary>
	/// Creates a new movie.
	/// </summary>
	/// <remarks>
	/// The movie must be linked to an existing genre and the title must be unique.
	/// </remarks>
	/// <param name="movieCreateDto">The movie to create.</param>
	/// <returns>The created movie.</returns>
	/// <response code="201">The movie was created.</response>
	/// <response code="400">Validation failed or the genre does not exist.</response>
	/// <response code="409">A movie with that title already exists.</response>
	[HttpPost]
	[Authorize(Roles = "Admin")]
	public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto movieCreateDto)
    {
		_logger.LogDebug("Creating movie {Title} with genre id {GenreId}", movieCreateDto.Title, movieCreateDto.GenreId);

		var movieDto = await _serviceManager.MovieService.CreateMovieAsync(movieCreateDto);

		return CreatedAtAction(nameof(GetMovie), new { id = movieDto.Id }, movieDto);
    }

	/// <summary>
	/// Deletes a movie.
	/// </summary>
	/// <param name="id">The id of the movie to delete.</param>
	/// <response code="204">The movie was deleted.</response>
	/// <response code="404">No movie with that id exists.</response>
	[HttpDelete("{id}")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> DeleteMovie(int id)
    {
		_logger.LogDebug("Deleting movie {MovieId}", id);

		await _serviceManager.MovieService.DeleteMovieAsync(id);

        return NoContent();
    }

	/// <summary>
	/// Partially updates a movie and its details with JSON Patch.
	/// </summary>
	/// <remarks>
	/// Send the header <c>Content-Type: application/json-patch+json</c>.
	/// Patchable paths: /title, /year, /duration, /synopsis, /language and /budget.
	/// The genre is changed with PUT.
	/// Example:
	///
	///     [
	///       { "op": "replace", "path": "/title", "value": "New title" },
	///       { "op": "replace", "path": "/budget", "value": 5000 }
	///     ]
	/// </remarks>
	/// <param name="id">The id of the movie to patch.</param>
	/// <param name="patchDocument">The JSON Patch operations to apply.</param>
	/// <response code="204">The movie was patched.</response>
	/// <response code="400">The patch is invalid or a validation or business rule was broken.</response>
	/// <response code="404">No movie with that id exists.</response>
	/// <response code="409">Another movie already has that title.</response>
	[HttpPatch("{id}")]
	[Authorize(Roles = "Admin")]
	public async Task<IActionResult> PatchMovie(int id, [FromBody] JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        if (patchDocument == null)
        {
            return BadRequest();
        }

		_logger.LogDebug("Patching movie {MovieId} with {OperationCount} operations", id, patchDocument.Operations.Count);

		await _serviceManager.MovieService.PatchMovieAsync(id, patchDocument);

        return NoContent();
	}
}
