using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Review {
    public int Id { get; set; }
    
    [Column(TypeName = "nvarchar(1024)")]
    public string Content { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    
    public int MovieId { get; set; }
    public Movie? Movie { get; set; }
    
    public string UserId { get; set; } = string.Empty;
    public CinemaUser? User { get; set; }
}