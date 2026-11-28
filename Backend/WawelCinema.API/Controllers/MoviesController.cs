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
}