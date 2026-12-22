namespace Lms.WebApi.Models;

public class CourseContent
{
    public Guid Id { get; set; } = Guid.NewGuid(); // Primary Key (auto-set by EFCore)
    public Guid CourseId { get; set; } // Foreign Key (references Course.Id)
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int Duration { get; set; } // duration in minutes
    public bool Mandatory { get; set; } = true;
    public int SequenceNumber { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property back to parent Course
    public Course Course { get; set; } = null!;
}
