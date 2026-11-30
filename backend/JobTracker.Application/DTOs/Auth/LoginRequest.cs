using System.ComponentModel.DataAnnotations;
namespace JobTracker.Application.DTOs.Auth;

public class LoginRequest 
{
    [Required]
    [StringLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty; 

    [Required]
    public string Password { get; set; } = string.Empty;
}
