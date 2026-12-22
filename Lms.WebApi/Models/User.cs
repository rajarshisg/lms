namespace Lms.WebApi.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid(); // Primary Key (auto-set by EFCore)
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Learner;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? PasswordHash { get; set; }
    
    // Navigation property: one User can have many Enrollments
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
