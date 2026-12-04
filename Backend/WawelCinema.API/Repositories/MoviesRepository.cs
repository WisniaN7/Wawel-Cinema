using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.Helpers;
using WawelCinema.Interfaces;
using WawelCinema.Models;

namespace WawelCinema.Repositories;

public class MoviesRepository : IMoviesRepository {
    private readonly ApplicationDBContext _dbContext;

    public MoviesRepository(ApplicationDBContext dbContext) {
        _dbContext = dbContext;
    }

    public Task<List<Movie>> GetAllAsync() => GetAllMoviesQuery().ToListAsync();

    public Task<List<Movie>> GetAllAsync(QueryObject query) {
        IQueryable<Movie> movies = GetAllMoviesQuery().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Title))
            movies = movies.Where(m => m.Title.Contains(query.Title));
        
        if (query.ReleaseDateFrom.HasValue)
            movies = movies.Where(m => m.ReleaseDate >= query.ReleaseDateFrom.Value);
        
        if (query.ReleaseDateTo.HasValue)
            movies = movies.Where(m => m.ReleaseDate <= query.ReleaseDateTo.Value);
        
        if (!string.IsNullOrWhiteSpace(query.SortBy)) {
            if (string.Equals(query.SortBy, "title", StringComparison.OrdinalIgnoreCase)) {
                movies = query.SortDescending ? movies.OrderByDescending(m => m.Title) : movies.OrderBy(m => m.Title);
            } else if (string.Equals(query.SortBy, "releaseDate", StringComparison.OrdinalIgnoreCase)) {
                movies = query.SortDescending ? movies.OrderByDescending(m => m.ReleaseDate) : movies.OrderBy(m => m.ReleaseDate);
            }
        }
        
        int skipNumber = (query.PageNumber - 1) * query.PageSize;
        return movies.Skip(skipNumber).Take(query.PageSize).ToListAsync();
    }
    
    public Task<Movie?> GetByIdAsync(int id) => GetAllMoviesQuery().FirstOrDefaultAsync(m => m.Id == id);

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
        existingMovie.Duration = movie.Duration;
        existingMovie.PosterUrl = movie.PosterUrl;
        existingMovie.ReleaseDate = movie.ReleaseDate;
        existingMovie.MovieGenres = movie.MovieGenres;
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

    private IQueryable<Movie> GetAllMoviesQuery() => _dbContext.Movies
        .Include(m => m.Reviews)
        .ThenInclude(r => r.User)
        .Include(m => m.MovieGenres)
        .ThenInclude(mg => mg.Genre);
}