using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Genre {
    public required int Id { get; init; }
    
    [Column(TypeName = "nvarchar(32)")]
    public required string Name { get; init; } = string.Empty;
}