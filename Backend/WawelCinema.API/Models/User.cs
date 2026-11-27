using System.ComponentModel.DataAnnotations.Schema;
using WawelCinema.Enums;

namespace WawelCinema.Models;

public class User {
    public required int Id { get; init; }
    
    [Column(TypeName = "nvarchar(32)")]
    public required string Username { get; init; } = string.Empty;
    
    [Column(TypeName = "nvarchar(128)")]
    public required string Email { get; init; } = string.Empty;
    
    [Column(TypeName = "nvarchar(128)")]
    public required string PasswordHash { get; init; } = string.Empty;
    
    public required UserRole Role { get; init; }

    public List<Review> Reviews { get; init; } = [];
}