
using WawelCinema.DTOs.Reviews;

namespace WawelCinema.DTOs.Movies;

public class MovieDTO {
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int DurationMinutes { get; init; }
    public Uri? PosterUrl { get; init; }
    public DateOnly ReleaseDate { get; init; }
    public List<ReviewDTO> Reviews { get; init; } = [];
}