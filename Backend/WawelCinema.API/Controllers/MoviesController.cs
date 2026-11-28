using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.DTOs.Movies;
using WawelCinema.Mappers;
using WawelCinema.Models;

namespace WawelCinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase {
    private readonly ApplicationDBContext _dbContext;

    public MoviesController(ApplicationDBContext dbContext) {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetMovies() {
        List<Movie> movies = await _dbContext.Movies.ToListAsync();
        IEnumerable<MovieDTO> moviesDTO = movies.Select(movie => movie.ToMovieDTO());
        return Ok(moviesDTO);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMovieById([FromRoute] int id) {
        Movie? movie = await _dbContext.Movies.FindAsync(id);

        if (movie is null)
            return NotFound();

        return Ok(movie.ToMovieDTO());
    }

    [HttpPost]
    public async Task<IActionResult> CreateMovie([FromBody] CreateMovieRequestDTO createMovieRequestDTO) {
        var movie = createMovieRequestDTO.ToMovie();
        await _dbContext.Movies.AddAsync(movie);
        await _dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMovieById), new { id = movie.Id }, movie.ToMovieDTO());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMovie([FromRoute] int id, [FromBody] UpdateMovieRequestDTO updateMovieRequestDTO) {
        Movie? movie = await _dbContext.Movies.FirstOrDefaultAsync(m => m.Id == id);

        if (movie is null)
            return NotFound();

        movie.Title = updateMovieRequestDTO.Title;
        movie.Description = updateMovieRequestDTO.Description;
        movie.DurationMinutes = updateMovieRequestDTO.DurationMinutes;
        movie.PosterUrl = updateMovieRequestDTO.PosterUrl;
        movie.ReleaseDate = updateMovieRequestDTO.ReleaseDate;

        await _dbContext.SaveChangesAsync();
        return Ok(movie.ToMovieDTO());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMovie([FromRoute] int id) {
        Movie? movie = await _dbContext.Movies.FirstOrDefaultAsync(m => m.Id == id);

        if (movie is null)
            return NotFound();

        _dbContext.Movies.Remove(movie);
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }
}