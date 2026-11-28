namespace WawelCinema.DTOs.Movies;

public class CreateMovieRequestDTO {
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int DurationMinutes { get; init; }
    public Uri? PosterUrl { get; init; }
    public DateOnly ReleaseDate { get; init; }
}