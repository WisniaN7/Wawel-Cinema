using System.ComponentModel.DataAnnotations.Schema;

namespace WawelCinema.Models;

public class Genre {
    public int Id { get; set; }
    
    [Column(TypeName = "nvarchar(32)")]
    public string Name { get; set; } = string.Empty;
    
    public List<MovieGenres> MovieGenres { get; set; } = [];
}