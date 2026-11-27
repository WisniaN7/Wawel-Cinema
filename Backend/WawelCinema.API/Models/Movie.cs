using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Movie {
    public required int Id { get; init; }
    
    [Column(TypeName = "nvarchar(128)")]
    public required string Title { get; init; } = string.Empty;
    
    [Column(TypeName = "nvarchar(1024)")]
    public required string Description { get; init; } = string.Empty;
    
    public required int DurationMinutes { get; init; }
    public required Uri PosterUrl { get; init; }
    public DateOnly ReleaseDate { get; init; }

    public List<Review> Reviews { get; init; } = [];
}