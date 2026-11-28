using WawelCinema.DTOs;
using WawelCinema.Models;

namespace WawelCinema.Mapper;

public static class MovieMapper {
    public static MovieDTO ToMovieDTO(this Movie movie) => new() {
        Id = movie.Id,
        Title = movie.Title,
        Description = movie.Description,
        DurationMinutes = movie.DurationMinutes,
        PosterUrl = movie.PosterUrl,
        ReleaseDate = movie.ReleaseDate
    };
}