using FluentResults;
using WawelCinema.DTOs.Movies;
using WawelCinema.Helpers;
using WawelCinema.Interfaces;
using WawelCinema.Mappers;
using WawelCinema.Models;

namespace WawelCinema.Services;

public class MoviesService : IMoviesService {
    private readonly IMoviesRepository _moviesRepository;
    private readonly IRepository<Genre> _genreRepository;
    private readonly IJointRepository<MovieGenre> _movieGenresRepository;

    public MoviesService(IMoviesRepository moviesRepository, IRepository<Genre> genreRepository, IJointRepository<MovieGenre> movieGenresRepository) {
        _moviesRepository = moviesRepository;
        _genreRepository = genreRepository;
        _movieGenresRepository = movieGenresRepository;
    }

    public Task<List<Movie>> GetAllAsync(QueryObject query) => _moviesRepository.GetAllAsync(query);
    
    public async Task<Result<Movie>> GetByIdAsync(int id) {
        Movie? movie = await _moviesRepository.GetByIdAsync(id);
        return movie is null ? Result.Fail(FailConstants.MOVIE_NOT_FOUND) : Result.Ok(movie);
    }

    public async Task<Result<Movie>> CreateAsync(CreateMovieRequestDTO createMovieRequestDTO) {
        Result<List<Genre>> genreValidationResult = await ValidateGenresAsync(createMovieRequestDTO.GenreIds);
        
        if (genreValidationResult.IsFailed)
            return Result.Fail(genreValidationResult.Errors);
        
        Movie createdMovie = await _moviesRepository.CreateAsync(createMovieRequestDTO.ToMovie());
        IEnumerable<Task<MovieGenre>> movieGenreTasks = createMovieRequestDTO.GenreIds.Select(genreId => _movieGenresRepository.CreateAsync(new MovieGenre { MovieId = createdMovie.Id, GenreId = genreId }));
        await Task.WhenAll(movieGenreTasks);
        return Result.Ok(createdMovie);
    }

    public async Task<Result<Movie>> UpdateAsync(int id, UpdateMovieRequestDTO updateMovieRequestDTO) {
        Result<List<Genre>> genreValidationResult = await ValidateGenresAsync(updateMovieRequestDTO.GenreIds);
        
        if (genreValidationResult.IsFailed)
            return Result.Fail(genreValidationResult.Errors);
        
        Movie? movie = await _moviesRepository.UpdateAsync(id, updateMovieRequestDTO.ToMovie());
        
        if (movie is null)
            return Result.Fail(FailConstants.MOVIE_NOT_FOUND);
        
        IEnumerable<Task<MovieGenre?>> deleteGenresTasks = movie.MovieGenres.Select(movieGenre => _movieGenresRepository.DeleteAsync(movieGenre));
        await Task.WhenAll(deleteGenresTasks);
        IEnumerable<Task<MovieGenre>> addGenresTasks = updateMovieRequestDTO.GenreIds.Select(genreId => _movieGenresRepository.CreateAsync(new MovieGenre { MovieId = movie.Id, GenreId = genreId }));
        await Task.WhenAll(addGenresTasks);
        
        return Result.Ok(movie);
    }
    
    public async Task<bool> DeleteAsync(int id) {
        Movie? result = await _moviesRepository.DeleteAsync(id);
        return result is not null;
    }
    
    private async Task<Result<List<Genre>>> ValidateGenresAsync(List<int> genreIds) {
        IEnumerable<Task<Genre?>> genreTasks = genreIds.Select(genreId => _genreRepository.GetByIdAsync(genreId));
        Genre?[] genres = await Task.WhenAll(genreTasks);
        List<Genre?> validGenres = genres.Where(genre => genre is not null).ToList();

        if (validGenres.Count == genreIds.Count)
            return Result.Ok(validGenres.Cast<Genre>().ToList());
        
        List<int> missing = genreIds.Except(validGenres.Select(g => g!.Id)).ToList();
        return Result.Fail($"Unknown genre ids: {string.Join(", ", missing)}");
    }
}