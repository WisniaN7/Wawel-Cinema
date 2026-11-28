using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Review {
    public int Id { get; init; }
    
    [Column(TypeName = "nvarchar(1024)")]
    public string Content { get; init; } = string.Empty;
    public int Rating { get; init; }
    public DateTime CreatedOn { get; init; }
    
    public int MovieId { get; init; }
    public Movie? Movie { get; init; }
    
    public int UserId { get; init; }
    public User? User { get; init; }
}