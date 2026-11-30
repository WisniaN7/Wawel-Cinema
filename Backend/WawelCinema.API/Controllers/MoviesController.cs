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
    private readonly IMoviesRepository _moviesRepository;

    public MoviesController(IMoviesRepository moviesRepository) {
        _moviesRepository = moviesRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetMovies([FromQuery] QueryObject query) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        List<Movie> movies = await _moviesRepository.GetAllAsync(query);
        IEnumerable<MovieDTO> moviesDTO = movies.Select(movie => movie.ToMovieDTO());
        return Ok(moviesDTO);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMovieById([FromRoute] int id) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Movie? movie = await _moviesRepository.GetByIdAsync(id);

        if (movie is null)
            return NotFound();

        return Ok(movie.ToMovieDTO());
    }

    [HttpPost]
    public async Task<IActionResult> CreateMovie([FromBody] CreateMovieRequestDTO createMovieRequestDTO) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var movie = createMovieRequestDTO.ToMovie();
        await _moviesRepository.CreateAsync(movie);
        return CreatedAtAction(nameof(GetMovieById), new { id = movie.Id }, movie.ToMovieDTO());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMovie([FromRoute] int id, [FromBody] UpdateMovieRequestDTO updateMovieRequestDTO) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Movie? movie = await _moviesRepository.UpdateAsync(id, updateMovieRequestDTO.ToMovie());
        return movie is null ? NotFound() : Ok(movie.ToMovieDTO());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMovie([FromRoute] int id) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Movie? movie = await _moviesRepository.DeleteAsync(id);
        return movie is null ? NotFound() : NoContent();
    }
}