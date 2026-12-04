using Microsoft.AspNetCore.Mvc;
using WawelCinema.DTOs.Genres;
using WawelCinema.Interfaces;
using WawelCinema.Mappers;
using WawelCinema.Models;

namespace WawelCinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenresController : ControllerBase {
    private readonly IRepository<Genre> _genresRepository;
    
    public GenresController(IRepository<Genre> genresRepository) {
        _genresRepository = genresRepository;
    }

    [HttpGet]
    [ProducesResponseType<IEnumerable<GenreDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetGenres() {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        List<Genre> genres = await _genresRepository.GetAllAsync();
        List<GenreDTO> genresDTO = genres.Select(genre => genre.ToGenreDTO()).ToList();
        return Ok(genresDTO);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<GenreDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetGenreById([FromRoute] int id) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Genre? genre = await _genresRepository.GetByIdAsync(id);

        if (genre is null)
            return NotFound();

        return Ok(genre.ToGenreDTO());
    }

    [HttpPost]
    [ProducesResponseType<GenreDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateGenre([FromBody] CreateGenreRequestDTO createGenreRequestDTO) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        var genre = createGenreRequestDTO.ToGenre();
        await _genresRepository.CreateAsync(genre);
        return Ok(genre.ToGenreDTO());
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<GenreDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateGenre([FromRoute] int id, UpdateGenreRequestDTO updateGenreRequestDTO) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        Genre? genre = await _genresRepository.UpdateAsync(id, updateGenreRequestDTO.ToGenre());
        return genre is null ? NotFound() : Ok(genre.ToGenreDTO());
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteGenre([FromRoute] int id) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Genre? genre = await _genresRepository.DeleteAsync(id);
        return genre is null ? NotFound() : NoContent();
    }
}