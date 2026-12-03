using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WawelCinema.DTOs.Movies;

public class UpdateMovieRequestDTO {
    [Required]
    [MinLength(1, ErrorMessage = $"{nameof(Title)} must be at least 1 characters long.")]
    [MaxLength(64, ErrorMessage = $"{nameof(Title)} must be at most 64 characters long.")]
    public string Title { get; init; } = string.Empty;
    
    [Required]
    [MinLength(8, ErrorMessage = $"{nameof(Description)} must be at least 8 characters long.")]
    [MaxLength(2048, ErrorMessage = $"{nameof(Description)} must be at most 2048 characters long.")]
    public string Description { get; init; } = string.Empty;
    
    [Required]
    [Range(typeof(TimeSpan), "00:00:00", "24:00:00", ErrorMessage = $"{nameof(Duration)} must be between 0 and 24 hours.")]
    public TimeSpan Duration { get; init; }
    
    [Required]
    [Url]
    public Uri? PosterUrl { get; init; }
    
    public DateOnly ReleaseDate { get; init; }
        
    [DefaultValue(new int[0])]
    public List<int> GenreIds { get; init; } = [];
}