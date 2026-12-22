using Lms.WebApi.Models;

namespace Lms.WebApi.Dtos;

public record CreateCourseContentProgressDto(
    Guid CourseContentId,
    Guid EnrollmentId,
    CourseContentProgressStatus Status
);

public record UpdateCourseContentProgressDto(
    Guid CourseContentId,
    Guid EnrollmentId,
    CourseContentProgressStatus Status
);

public record GetCourseContentProgressDto(
    Guid Id,
    Guid CourseContentId,
    Guid EnrollmentId,
    CourseContentProgressStatus Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? CompletedAt
);