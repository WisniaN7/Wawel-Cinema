using FluentResults;
using WawelCinema.DTOs.Movies;
using WawelCinema.Helpers;
using WawelCinema.Models;

namespace WawelCinema.Interfaces;

public interface IMoviesService {
    Task<List<Movie>> GetAllAsync(QueryObject query);
    Task<Result<Movie>> GetByIdAsync(int id);
    Task<Result<Movie>> CreateAsync(CreateMovieRequestDTO createMovieRequestDTO);
    Task<Result<Movie>> UpdateAsync(int id, UpdateMovieRequestDTO updateMovieRequestDTO);
    Task<bool> DeleteAsync(int id);
}