using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.DTOs.Movies;
using WawelCinema.Interfaces;
using WawelCinema.Mappers;
using WawelCinema.Models;

namespace WawelCinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase {
    private readonly IMovieRepository _movieRepository;

    public MoviesController(IMovieRepository movieRepository) {
        _movieRepository = movieRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetMovies() {
        List<Movie> movies = await _movieRepository.GetAllAsync();
        IEnumerable<MovieDTO> moviesDTO = movies.Select(movie => movie.ToMovieDTO());
        return Ok(moviesDTO);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMovieById([FromRoute] int id) {
        Movie? movie = await _movieRepository.GetByIdAsync(id);

        if (movie is null)
            return NotFound();

        return Ok(movie.ToMovieDTO());
    }

    [HttpPost]
    public async Task<IActionResult> CreateMovie([FromBody] CreateMovieRequestDTO createMovieRequestDTO) {
        var movie = createMovieRequestDTO.ToMovie();
        await _movieRepository.CreateAsync(movie);
        return CreatedAtAction(nameof(GetMovieById), new { id = movie.Id }, movie.ToMovieDTO());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMovie([FromRoute] int id, [FromBody] UpdateMovieRequestDTO updateMovieRequestDTO) {
        Movie? movie = await _movieRepository.UpdateAsync(id, updateMovieRequestDTO);
        return movie is null ? NotFound() : Ok(movie.ToMovieDTO());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMovie([FromRoute] int id) {
        Movie? movie = await _movieRepository.DeleteAsync(id);
        return movie is null ? NotFound() : NoContent();
    }
}