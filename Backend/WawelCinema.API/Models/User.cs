using System.ComponentModel.DataAnnotations.Schema;
using WawelCinema.Enums;

namespace WawelCinema.Models;

public class User {
    public int Id { get; init; }
    
    [Column(TypeName = "nvarchar(32)")]
    public string Username { get; init; } = string.Empty;
    
    [Column(TypeName = "nvarchar(128)")]
    public string Email { get; init; } = string.Empty;
    
    [Column(TypeName = "nvarchar(128)")]
    public string PasswordHash { get; init; } = string.Empty;
    
    public UserRole Role { get; init; }

    public List<Review> Reviews { get; init; } = [];
}