using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.Interfaces;
using WawelCinema.Models;

namespace WawelCinema.Repositories;

public class MovieGenresRepository : IJointRepository<MovieGenre> {
    private readonly ApplicationDBContext _dbContext;
    
    public MovieGenresRepository(ApplicationDBContext dbContext) {
        _dbContext = dbContext;
    }

    public Task<List<MovieGenre>> GetAllAsync() => _dbContext.MovieGenres.ToListAsync();
    
    public async Task<MovieGenre> CreateAsync(MovieGenre entity) {
        await _dbContext.MovieGenres.AddAsync(entity);
        await _dbContext.SaveChangesAsync();
        return entity;
    }

    public async Task<MovieGenre?> DeleteAsync(MovieGenre entity) {
        MovieGenre? existingMovieGenre = _dbContext.MovieGenres.FirstOrDefault(mg => mg.MovieId == entity.MovieId && mg.GenreId == entity.GenreId);

        if (existingMovieGenre is null)
            return null;

        _dbContext.MovieGenres.Remove(existingMovieGenre);
        await _dbContext.SaveChangesAsync();
        return existingMovieGenre;
    }
}