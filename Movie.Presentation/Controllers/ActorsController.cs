using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movie.Core.Dtos;
using Movie.Core.Paging;
using Movie.Service.Contracts;

[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ActorsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public ActorsController(IServiceManager serviceManager)
    {
		_serviceManager = serviceManager;
    }

    // GET: api/Actors
    [HttpGet]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActor([FromQuery] PagingParameters paging)
    {
        var actorDtos = await _serviceManager.ActorService.GetActorsAsync(paging);

        return Ok(actorDtos);
    }

    // GET: api/Actors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actorDto = await _serviceManager.ActorService.GetActorByIdAsync(id);

        return actorDto;
    }

    // PUT: api/Actors/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto actorUpdateDto)
    {
        await _serviceManager.ActorService.UpdateActorAsync(id, actorUpdateDto);

        return NoContent();
    }

    // POST: api/Actors
    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto createActorDto)
    {
        var actorDto = await _serviceManager.ActorService.CreateActorAsync(createActorDto);

        return CreatedAtAction(nameof(GetActor), new { id = actorDto.Id }, actorDto);
    }

    // DELETE: api/Actors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int id)
    {
        await _serviceManager.ActorService.DeleteActorAsync(id);

        return NoContent();
    }

    // POST: api/movies/3/actors/2
	[HttpPost("~/api/movies/{movieId}/actors/{actorId}")]
    public async Task<IActionResult> PostActorToMovie(int movieId, int actorId)
    {
        await _serviceManager.ActorService.AddActorToMovieAsync(movieId, actorId);

		return NoContent();
	}

    // POST /api/movies/{movieId}/actors
    [HttpPost("~/api/movies/{movieId}/actors")]
    public async Task<IActionResult> PostMovieActor(int movieId, MovieActorCreateDto movieActorCreateDto)
    {
        await _serviceManager.ActorService.AddMovieActorAsync(movieId, movieActorCreateDto);

		return NoContent();
	}
    
}
