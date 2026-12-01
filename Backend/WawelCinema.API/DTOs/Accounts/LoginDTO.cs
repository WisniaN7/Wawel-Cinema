using System.ComponentModel.DataAnnotations;

namespace WawelCinema.DTOs.Accounts;

public class LoginDTO {
    [Required]
    public string UserName { get; set; }

    [Required]
    public string Password { get; set; }
}