using WawelCinema.DTOs.Genres;
using WawelCinema.DTOs.Reviews;

namespace WawelCinema.DTOs.Movies;

public class MovieDTO {
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public TimeSpan Duration { get; init; }
    public Uri? PosterUrl { get; init; }
    public DateOnly ReleaseDate { get; init; }
    public List<ReviewDTO> Reviews { get; init; } = [];
    public List<GenreDTO> Genres { get; init; } = [];
}