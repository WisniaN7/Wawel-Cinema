using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Cinema {
    public int Id { get; set; }
    
    [Column(TypeName = "nvarchar(128)")]
    public string Name { get; set; } = string.Empty;
    
    [Column(TypeName = "nvarchar(256)")]
    public string Address { get; set; } = string.Empty;
    
    [Column(TypeName = "nvarchar(128)")]
    public string Email { get; set; } = string.Empty;
    
    public int PhoneNumber { get; set; }
}