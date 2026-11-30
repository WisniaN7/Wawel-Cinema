using WawelCinema.DTOs.Movies;
using WawelCinema.Models;

namespace WawelCinema.Mappers;

public static class MovieMapper {
    public static MovieDTO ToMovieDTO(this Movie movie) => new() {
        Id = movie.Id,
        Title = movie.Title,
        Description = movie.Description,
        DurationMinutes = movie.DurationMinutes,
        PosterUrl = movie.PosterUrl,
        ReleaseDate = movie.ReleaseDate,
        Reviews = movie.Reviews.Select(review => review.ToReviewDTO()).ToList()
    };

    public static Movie ToMovie(this CreateMovieRequestDTO createMovieRequestDTO) => new() {
        Title = createMovieRequestDTO.Title,
        Description = createMovieRequestDTO.Description,
        DurationMinutes = createMovieRequestDTO.DurationMinutes,
        PosterUrl = createMovieRequestDTO.PosterUrl,
        ReleaseDate = createMovieRequestDTO.ReleaseDate
    };
    
    public static Movie ToMovie(this UpdateMovieRequestDTO updateMovieRequestDTO) => new() {
        Title = updateMovieRequestDTO.Title,
        Description = updateMovieRequestDTO.Description,
        DurationMinutes = updateMovieRequestDTO.DurationMinutes,
        PosterUrl = updateMovieRequestDTO.PosterUrl,
        ReleaseDate = updateMovieRequestDTO.ReleaseDate
    };
}