using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Movie {
    public int Id { get; set; }
    
    [Column(TypeName = "nvarchar(128)")]
    public string Title { get; set; } = string.Empty;
    
    [Column(TypeName = "nvarchar(1024)")]
    public string Description { get; set; } = string.Empty;
    
    public TimeSpan Duration { get; set; }
    public Uri? PosterUrl { get; set; }
    public DateOnly ReleaseDate { get; set; }

    public List<Review> Reviews { get; set; } = [];
    public List<MovieGenres> MovieGenres { get; set; } = [];
}