using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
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
    
    public async Task<Movie?> UpdateAsync(int id, Movie movie) {
        Movie? existingMovie = await _dbContext.Movies.FirstOrDefaultAsync(m => m.Id == id);

        if (existingMovie is null)
            return null;

        existingMovie.Title = movie.Title;
        existingMovie.Description = movie.Description;
        existingMovie.DurationMinutes = movie.DurationMinutes;
        existingMovie.PosterUrl = movie.PosterUrl;
        existingMovie.ReleaseDate = movie.ReleaseDate;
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

    public Task<bool> MovieExists(int id) => _dbContext.Movies.AnyAsync(m => m.Id == id);
}