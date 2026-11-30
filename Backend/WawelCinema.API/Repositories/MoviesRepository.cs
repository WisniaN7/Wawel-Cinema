using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.DTOs.Movies;
using WawelCinema.Interfaces;
using WawelCinema.Models;

namespace WawelCinema.Repositories;

public class MoviesRepository : IMoviesRepository {
    private readonly ApplicationDBContext _dbContext;

    public MoviesRepository(ApplicationDBContext dbContext) {
        _dbContext = dbContext;
    }

    public Task<List<Movie>> GetAllAsync() => _dbContext.Movies.Include(m => m.Reviews).ToListAsync();
    public Task<Movie?> GetByIdAsync(int id) => _dbContext.Movies.Include(m => m.Reviews).FirstOrDefaultAsync(m => m.Id == id);

    public async Task<Movie> CreateAsync(Movie movie) {
        await _dbContext.Movies.AddAsync(movie);
        await _dbContext.SaveChangesAsync();
        return movie;
    }
    
    public async Task<Movie?> UpdateAsync(int id, UpdateMovieRequestDTO updateMovieRequestDTO) {
        Movie? existingMovie = await _dbContext.Movies.FirstOrDefaultAsync(m => m.Id == id);

        if (existingMovie is null)
            return null;

        existingMovie.Title = updateMovieRequestDTO.Title;
        existingMovie.Description = updateMovieRequestDTO.Description;
        existingMovie.DurationMinutes = updateMovieRequestDTO.DurationMinutes;
        existingMovie.PosterUrl = updateMovieRequestDTO.PosterUrl;
        existingMovie.ReleaseDate = updateMovieRequestDTO.ReleaseDate;
        await _dbContext.SaveChangesAsync();
        return existingMovie;
    }
    
    public async Task<Movie?> DeleteAsync(int id) {
        Movie? movie = await _dbContext.Movies.FirstOrDefaultAsync(m => m.Id == id);

        if (movie is null)
            return null;

        _dbContext.Movies.Remove(movie);
        await _dbContext.SaveChangesAsync();
        return movie;
    }
}