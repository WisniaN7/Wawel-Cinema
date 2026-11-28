
namespace WawelCinema.DTOs.Movies;

public class MovieDTO {
    public required int Id { get; init; }
    public required string Title { get; init; } = string.Empty;
    public required string Description { get; init; } = string.Empty;
    public required int DurationMinutes { get; init; }
    public required Uri? PosterUrl { get; init; }
    public DateOnly ReleaseDate { get; init; }
}