using System.ComponentModel.DataAnnotations.Schema;
using WawelCinema.Enums;

namespace WawelCinema.Models;

public class User {
    public int Id { get; set; }
    
    [Column(TypeName = "nvarchar(32)")]
    public string Username { get; set; } = string.Empty;
    
    [Column(TypeName = "nvarchar(128)")]
    public string Email { get; set; } = string.Empty;
    
    [Column(TypeName = "nvarchar(128)")]
    public string PasswordHash { get; set; } = string.Empty;
    
    public UserRole Role { get; set; }

    public List<Review> Reviews { get; set; } = [];
}