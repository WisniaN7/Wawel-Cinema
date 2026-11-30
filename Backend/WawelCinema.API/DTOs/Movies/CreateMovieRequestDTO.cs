using System.ComponentModel.DataAnnotations;

namespace WawelCinema.DTOs.Movies;

public class CreateMovieRequestDTO {
    [Required]
    [MinLength(2, ErrorMessage = $"{nameof(Title)} must be at least 2 characters long.")]
    [MaxLength(64, ErrorMessage = $"{nameof(Title)} must be at most 64 characters long.")]
    public string Title { get; init; } = string.Empty;
    
    [Required]
    [MinLength(10, ErrorMessage = $"{nameof(Description)} must be at least 10 characters long.")]
    [MaxLength(2048, ErrorMessage = $"{nameof(Description)} must be at most 2048 characters long.")]
    public string Description { get; init; } = string.Empty;
    
    [Required]
    [Range(0, 1440, ErrorMessage = $"{nameof(DurationMinutes)} must be between 0 and 1440 minutes.")]
    public int DurationMinutes { get; init; }
    
    [Required]
    [Url]
    public Uri? PosterUrl { get; init; }
    
    [Required]
    public DateOnly ReleaseDate { get; init; }
}