using WawelCinema.DTOs.Movies;
using WawelCinema.Models;

namespace WawelCinema.Mappers;

public static class MovieMapper {
    public static MovieDTO ToMovieDTO(this Movie movie) => new() {
        Id = movie.Id,
        Title = movie.Title,
        Description = movie.Description,
        Duration = movie.Duration,
        PosterUrl = movie.PosterUrl,
        ReleaseDate = movie.ReleaseDate,
        Reviews = movie.Reviews.Select(review => review.ToReviewDTO()).ToList(),
        Genres = movie.MovieGenres.Select(movieGenre => movieGenre.Genre.ToGenreDTO()).ToList(),
    };

    public static Movie ToMovie(this CreateMovieRequestDTO createMovieRequestDTO) => new() {
        Title = createMovieRequestDTO.Title,
        Description = createMovieRequestDTO.Description,
        Duration = createMovieRequestDTO.Duration,
        PosterUrl = createMovieRequestDTO.PosterUrl,
        ReleaseDate = createMovieRequestDTO.ReleaseDate
    };
    
    public static Movie ToMovie(this UpdateMovieRequestDTO updateMovieRequestDTO) => new() {
        Title = updateMovieRequestDTO.Title,
        Description = updateMovieRequestDTO.Description,
        Duration = updateMovieRequestDTO.Duration,
        PosterUrl = updateMovieRequestDTO.PosterUrl,
        ReleaseDate = updateMovieRequestDTO.ReleaseDate
    };
}