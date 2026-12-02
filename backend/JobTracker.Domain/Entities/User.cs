using System.ComponentModel.DataAnnotations;

namespace JobTracker.Domain.Entities;

public class User
{
  [Key]
  public int Id { get; set; }

  public required string Email { get; set; }

  public string PasswordHash { get; set; } = string.Empty;

  public required string FirstName { get; set; }

  public required string LastName { get; set; }

  public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
}
