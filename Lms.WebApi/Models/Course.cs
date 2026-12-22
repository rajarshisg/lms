namespace Lms.WebApi.Models;

public class Course
{
    public Guid Id { get; set; } = Guid.NewGuid(); // Primary Key (auto-set by EFCore)
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties (Load related data from other tables)
    public ICollection<CourseContent> Contents { get; set; } = new List<CourseContent>(); // One-to-Many (Course has many contents)
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>(); // One-to-Many (Course has many enrollments)
}
