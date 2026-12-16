using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Movie.Core.Dtos;
using Movie.Core.Paging;
using Movie.Service.Contracts;

namespace Movie.Presentation.Controllers;

/// <summary>
/// Manages actors and links actors to movies.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ActorsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
	private readonly ILogger<ActorsController> _logger;
	public ActorsController(IServiceManager serviceManager, ILogger<ActorsController> logger)
    {
		_serviceManager = serviceManager;
		_logger = logger;
    }

	/// <summary>
	/// Gets a paged list of actors.
	/// </summary>
	/// <param name="paging">Page number and page size.</param>
	/// <response code="200">The actors were returned.</response>
	[HttpGet]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActor([FromQuery] PagingParameters paging)
    {
		_logger.LogDebug("Fetching actors, page {Page} with page size {PageSize}", paging.Page, paging.PageSize);

		var actorDtos = await _serviceManager.ActorService.GetActorsAsync(paging);

        return Ok(actorDtos);
    }

	/// <summary>
	/// Gets a single actor.
	/// </summary>
	/// <param name="id">The id of the actor.</param>
	/// <response code="200">The actor was returned.</response>
	/// <response code="404">No actor with that id exists.</response>
	[HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
		_logger.LogDebug("Fetching actor {ActorId}", id);

		var actorDto = await _serviceManager.ActorService.GetActorByIdAsync(id);

        return actorDto;
    }

	/// <summary>
	/// Updates an actor.
	/// </summary>
	/// <param name="id">The id of the actor to update.</param>
	/// <param name="actorUpdateDto">The new values for the actor.</param>
	/// <response code="204">The actor was updated.</response>
	/// <response code="400">Validation failed.</response>
	/// <response code="404">No actor with that id exists.</response>
	[HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto actorUpdateDto)
    {
		_logger.LogDebug("Updating actor {ActorId}", id);

		await _serviceManager.ActorService.UpdateActorAsync(id, actorUpdateDto);

        return NoContent();
    }

	/// <summary>
	/// Creates a new actor.
	/// </summary>
	/// <param name="createActorDto">The actor to create.</param>
	/// <response code="201">The actor was created.</response>
	/// <response code="400">Validation failed.</response>
	[HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto createActorDto)
    {
		_logger.LogDebug("Creating actor {ActorName}", createActorDto.Name);

		var actorDto = await _serviceManager.ActorService.CreateActorAsync(createActorDto);

        return CreatedAtAction(nameof(GetActor), new { id = actorDto.Id }, actorDto);
    }

	/// <summary>
	/// Deletes an actor.
	/// </summary>
	/// <param name="id">The id of the actor to delete.</param>
	/// <response code="204">The actor was deleted.</response>
	/// <response code="404">No actor with that id exists.</response>
	[HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int id)
    {
		_logger.LogDebug("Deleting actor {ActorId}", id);

		await _serviceManager.ActorService.DeleteActorAsync(id);

        return NoContent();
    }

	/// <summary>
	/// Links an existing actor to a movie, without a role.
	/// </summary>
	/// <remarks>
	/// The same actor cannot be linked to the same movie twice. A documentary cannot
	/// have more than 10 actors or a budget over 1,000,000.
	/// </remarks>
	/// <param name="movieId">The id of the movie.</param>
	/// <param name="actorId">The id of the actor.</param>
	/// <response code="204">The actor was linked to the movie.</response>
	/// <response code="400">The documentary rule was broken.</response>
	/// <response code="404">No movie or actor with that id exists.</response>
	/// <response code="409">The actor is already linked to the movie.</response>
	[HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/actors/{actorId}")]
	public async Task<IActionResult> PostActorToMovie(int movieId, int actorId)
    {
		_logger.LogDebug("Linking actor {ActorId} to movie {MovieId}", actorId, movieId);

		await _serviceManager.ActorService.AddActorToMovieAsync(movieId, actorId);

		return NoContent();
	}

	/// <summary>
	/// Links an existing actor to a movie with a role.
	/// </summary>
	/// <remarks>
	/// The same actor cannot be linked to the same movie twice. A documentary cannot
	/// have more than 10 actors or a budget over 1,000,000.
	/// </remarks>
	/// <param name="movieId">The id of the movie.</param>
	/// <param name="movieActorCreateDto">The actor id and the role.</param>
	/// <response code="204">The actor was linked to the movie.</response>
	/// <response code="400">Validation failed or the documentary rule was broken.</response>
	/// <response code="404">No movie or actor with that id exists.</response>
	/// <response code="409">The actor is already linked to the movie.</response>
	[HttpPost("~/api/v{version:apiVersion}/movies/{movieId}/actors")]
	public async Task<IActionResult> PostMovieActor(int movieId, MovieActorCreateDto movieActorCreateDto)
    {
		_logger.LogDebug("Linking actor {ActorId} to movie {MovieId} with role {Role}", movieActorCreateDto.ActorId, movieId, movieActorCreateDto.Role);

		await _serviceManager.ActorService.AddMovieActorAsync(movieId, movieActorCreateDto);

		return NoContent();
	}
    
}
