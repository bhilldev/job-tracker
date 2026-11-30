namespace JobTracker.Application.DTOs.Auth;

public class AuthResponse
{
  public int Id { get; set; }
  public required string Email { get; set; }
  public required string FirstName { get; set; }
  public required string LastName { get; set; }
}
