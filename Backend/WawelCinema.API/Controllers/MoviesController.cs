using FluentResults;
using Microsoft.AspNetCore.Mvc;
using WawelCinema.DTOs.Movies;
using WawelCinema.Helpers;
using WawelCinema.Interfaces;
using WawelCinema.Mappers;
using WawelCinema.Models;

namespace WawelCinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase {
    private readonly IMoviesService _moviesService;

    public MoviesController(IMoviesService moviesService) {
        _moviesService = moviesService;
    }

    [HttpGet]
    [ProducesResponseType<IEnumerable<MovieDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMovies([FromQuery] QueryObject query) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        List<Movie> movies = await _moviesService.GetAllAsync(query);
        IEnumerable<MovieDTO> moviesDTO = movies.Select(movie => movie.ToMovieDTO());
        return Ok(moviesDTO);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<MovieDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMovieById([FromRoute] int id) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Result<Movie> movieResult = await _moviesService.GetByIdAsync(id);

        if (movieResult.IsFailed)
            return NotFound();

        return Ok(movieResult.Value.ToMovieDTO());
    }

    [HttpPost]
    [ProducesResponseType<MovieDTO>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateMovie([FromBody] CreateMovieRequestDTO createMovieRequestDTO) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Result<Movie> createMovieResult = await _moviesService.CreateAsync(createMovieRequestDTO);
        
        if (createMovieResult.IsFailed)
            return BadRequest(createMovieResult.Errors);
        
        return CreatedAtAction(nameof(GetMovieById), new { id = createMovieResult.Value.Id }, createMovieResult.Value.ToMovieDTO());
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<MovieDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateMovie([FromRoute] int id, [FromBody] UpdateMovieRequestDTO updateMovieRequestDTO) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Result<Movie> updateMovieResult = await _moviesService.UpdateAsync(id, updateMovieRequestDTO);
        
        if (updateMovieResult.IsFailed)
            return updateMovieResult.Errors.Any(e => e.Message == FailConstants.MOVIE_NOT_FOUND) ? NotFound() : BadRequest(updateMovieResult.Errors);
        
        return Ok(updateMovieResult.Value.ToMovieDTO());
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMovie([FromRoute] int id) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        return await _moviesService.DeleteAsync(id) ? NoContent() : NotFound();
    }
}