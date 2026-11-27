using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Review {
    public required int Id { get; init; }
    
    [Column(TypeName = "nvarchar(1024)")]
    public required string Content { get; init; } = string.Empty;
    public required int Rating { get; init; }
    public required DateTime CreatedOn { get; init; }
    
    public required int MovieId { get; init; }
    public Movie? Movie { get; init; }
    
    public required int UserId { get; init; }
    public User? User { get; init; }
}