using WawelCinema.DTOs.Movies;
using WawelCinema.Models;

namespace WawelCinema.Interfaces;

public interface IMovieRepository {
    Task<List<Movie>> GetAllAsync();
    Task<Movie?> GetByIdAsync(int id);
    Task<Movie> CreateAsync(Movie movie);
    Task<Movie?> UpdateAsync(int id, UpdateMovieRequestDTO updateMovieRequestDTO);
    Task<Movie?> DeleteAsync(int id);
}