namespace Lms.WebApi.Dtos;

public record CreateCourseEnrollmentDto(Guid CourseId);
public record GetCourseEnrollmentDto(Guid Id, Guid CourseId, Guid UserId, bool IsCompleted, DateTime EnrolledAt, DateTime? CompletedAt);