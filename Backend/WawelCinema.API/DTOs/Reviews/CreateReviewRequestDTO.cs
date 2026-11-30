using System.ComponentModel.DataAnnotations;

namespace WawelCinema.DTOs.Reviews;

public class CreateReviewRequestDTO {
    [Required]
    [MinLength(4, ErrorMessage = $"{nameof(Content)} must be at least 4 characters long.")]
    [MaxLength(2048, ErrorMessage = $"{nameof(Content)} must be at most 2048 characters long.")]
    public string Content { get; init; } = string.Empty;
    
    [Required]
    [Range(1, 5, ErrorMessage = $"{nameof(Rating)} must be between 1 and 5.")]
    public int Rating { get; init; }
}