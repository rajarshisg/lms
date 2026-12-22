namespace Lms.WebApi.Models;

public class CourseContentProgress
{
    public Guid Id { get; set; } = Guid.NewGuid(); // Primary Key (auto-set by EFCore)
    public Guid CourseContentId { get; set; } // Foreign Key (references CourseContent.Id)
    public Guid EnrollmentId { get; set; } // Foreign Key (references Enrollment.Id)
    public CourseContentProgressStatus Status { get; set; } = CourseContentProgressStatus.NotStarted;
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public CourseContent CourseContent { get; set; } = null!;
    public Enrollment Enrollment { get; set; } = null!;
}