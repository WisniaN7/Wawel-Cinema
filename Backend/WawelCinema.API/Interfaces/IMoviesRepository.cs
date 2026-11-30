using WawelCinema.Models;

namespace WawelCinema.Interfaces;

public interface IMoviesRepository {
    Task<List<Movie>> GetAllAsync();
    Task<Movie?> GetByIdAsync(int id);
    Task<Movie> CreateAsync(Movie movie);
    Task<Movie?> UpdateAsync(int id, Movie movie);
    Task<Movie?> DeleteAsync(int id);
    Task<bool> MovieExists(int id);
}