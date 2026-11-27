using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Cinema {
    public required int Id { get; init; }
    
    [Column(TypeName = "nvarchar(128)")]
    public required string Name { get; init; } = string.Empty;
    
    [Column(TypeName = "nvarchar(256)")]
    public required string Address { get; init; } = string.Empty;
    
    [Column(TypeName = "nvarchar(128)")]
    public string Email { get; init; } = string.Empty;
    
    public int PhoneNumber { get; init; }
}