namespace Lms.WebApi.Models;

public class Enrollment
{
    public Guid Id { get; set; } = Guid.NewGuid(); // Primary Key (auto-set by EFCore)
    public Guid UserId { get; set; } // Foreign Key (references User.Id)
    public Guid CourseId { get; set; } // Foreign Key (references Course.Id)
    public CourseContentProgressStatus Status { get; set; } = CourseContentProgressStatus.NotStarted;
    public bool IsCompleted { get; set; } = false;
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; } = null;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
