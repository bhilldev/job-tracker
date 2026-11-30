using System.ComponentModel.DataAnnotations;
namespace JobTracker.Application.DTOs.Auth;

public class RegisterRequest 
{
    [Required]
    [StringLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty; 

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty; 

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty; 

    [Required]
    [StringLength(128, MinimumLength = 15)]
    public string Password { get; set; } = string.Empty;
}
