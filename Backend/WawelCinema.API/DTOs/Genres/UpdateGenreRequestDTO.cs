using System.ComponentModel.DataAnnotations;

namespace WawelCinema.DTOs.Genres;

public class UpdateGenreRequestDTO {
    [Required]
    [MaxLength(64)]
    public string Name { get; set; } = string.Empty;
}