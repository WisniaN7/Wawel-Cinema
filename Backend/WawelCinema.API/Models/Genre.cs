using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Genre {
    public int Id { get; init; }
    
    [Column(TypeName = "nvarchar(32)")]
    public string Name { get; init; } = string.Empty;
}