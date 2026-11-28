using Microsoft.AspNetCore.Mvc;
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
    public IActionResult GetMovies() {
        var movies = _dbContext.Movies.ToList()
            .Select(movie => movie.ToMovieDTO());
        
        return Ok(movies);
    }
    
    [HttpGet("{id:int}")]
    public IActionResult GetMovieById([FromRoute] int id) {
        Movie? movie = _dbContext.Movies.Find(id);
        
        if (movie is null)
            return NotFound();
        
        return Ok(movie.ToMovieDTO());
    }

    [HttpPost]
    public IActionResult CreateMovie([FromBody] CreateMovieRequestDTO createMovieRequestDTO) {
        var movie = createMovieRequestDTO.ToMovie();
        _dbContext.Movies.Add(movie);
        _dbContext.SaveChanges();
        return CreatedAtAction(nameof(GetMovieById), new { id = movie.Id }, movie.ToMovieDTO());
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateMovie([FromRoute] int id, [FromBody] UpdateMovieRequestDTO updateMovieRequestDTO) {
        Movie? movie = _dbContext.Movies.FirstOrDefault(m => m.Id == id);
     
        if (movie is null)
            return NotFound();
        
        movie.Title = updateMovieRequestDTO.Title;
        movie.Description = updateMovieRequestDTO.Description;
        movie.DurationMinutes = updateMovieRequestDTO.DurationMinutes;
        movie.PosterUrl = updateMovieRequestDTO.PosterUrl;
        movie.ReleaseDate = updateMovieRequestDTO.ReleaseDate;
        
        _dbContext.SaveChanges();
        return Ok(movie.ToMovieDTO());
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteMovie([FromRoute] int id) {
        Movie? movie = _dbContext.Movies.FirstOrDefault(m => m.Id == id);

        if (movie is null)
            return NotFound();

        _dbContext.Movies.Remove(movie);
        _dbContext.SaveChanges();
        return NoContent();
    }
}