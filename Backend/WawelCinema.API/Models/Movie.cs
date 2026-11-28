using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Movie {
    public int Id { get; init; }
    
    [Column(TypeName = "nvarchar(128)")]
    public string Title { get; init; } = string.Empty;
    
    [Column(TypeName = "nvarchar(1024)")]
    public string Description { get; init; } = string.Empty;
    
    public int DurationMinutes { get; init; }
    public Uri? PosterUrl { get; init; }
    public DateOnly ReleaseDate { get; init; }

    public List<Review> Reviews { get; init; } = [];
}