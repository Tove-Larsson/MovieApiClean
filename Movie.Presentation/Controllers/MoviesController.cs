using Asp.Versioning;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Movie.Core.Dtos;
using Movie.Core.Paging;
using Movie.Service.Contracts;

[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class MoviesController(IServiceManager serviceManager) : ControllerBase
{
    private readonly IServiceManager _serviceManager = serviceManager;

	// GET: api/Movies
	[HttpGet]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovie([FromQuery] PagingParameters paging, string? genre, int? year)
    {
        var pagedMovies = await _serviceManager.MovieService.GetMoviesAsync(paging, genre, year);

		return Ok(pagedMovies);
	}

    // GET: api/Movies/5
    [HttpGet("{id}")]
	[MapToApiVersion("1.0")]
	public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movieDto = await _serviceManager.MovieService.GetMovieByIdAsync(id);

        return movieDto;
    }

	// GET: api/v2/Movies/5
	[HttpGet("{id}")]
	[MapToApiVersion("2.0")]
	public async Task<ActionResult<MovieDtoV2>> GetMovieV2(int id)
	{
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

	// GET: api/Movies/5/details
	[HttpGet("{id}/details")]
	public async Task<ActionResult<MovieDetailDto>> GetDetails(int id)
    {
        var movieDetailDto = await _serviceManager.MovieService.GetMovieDetailsAsync(id);

        return movieDetailDto;
    }

    // PUT: api/Movies/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto updateMovieDto)
    {
        await _serviceManager.MovieService.UpdateMovieAsync(id, updateMovieDto);

        return NoContent();
    }

    // POST: api/Movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto movieCreateDto)
    {
		var movieDto = await _serviceManager.MovieService.CreateMovieAsync(movieCreateDto);

		return CreatedAtAction(nameof(GetMovie), new { id = movieDto.Id }, movieDto);
    }

    // DELETE: api/Movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        await _serviceManager.MovieService.DeleteMovieAsync(id);

        return NoContent();
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchMovie(int id, [FromBody] JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        if (patchDocument == null)
        {
            return BadRequest();
        }

        await _serviceManager.MovieService.PatchMovieAsync(id, patchDocument);

        return NoContent();
	}
}
