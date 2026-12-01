using WawelCinema.DTOs.Genres;
using WawelCinema.Models;

namespace WawelCinema.Mappers;

public static class GenreMapper {
    public static GenreDTO ToGenreDTO(this Genre genre) => new() {
        Id = genre.Id,
        Name = genre.Name
    };

    public static Genre ToGenre(this CreateGenreRequestDTO genreRequestDTO) => new() {
        Name = genreRequestDTO.Name
    };

    public static Genre ToGenre(this UpdateGenreRequestDTO genreRequestDTO) => new() {
        Name = genreRequestDTO.Name
    };
}