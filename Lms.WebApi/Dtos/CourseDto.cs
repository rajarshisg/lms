namespace Lms.WebApi.Dtos;

public record CreateCourseDto(string Title, string Description);

public record UpdateCourseDto(string Title, string Description);

public record CourseListItemDto(Guid Id, string Title, string Description, DateTime CreatedAt, DateTime UpdatedAt);

public record CourseContentItemDto(
    Guid Id,
    string Title,
    string Content,
    int Duration,
    bool Mandatory,
    int SequenceNumber,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public record CourseDetailsDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    IReadOnlyList<CourseContentItemDto> Contents);

public record CreateCourseContentDto(
    Guid CourseId,
    string Title,
    string Content,
    int Duration,
    bool Mandatory,
    int SequenceNumber);

public record UpdateCourseContentDto(
    Guid CourseId,
    string Title,
    string Content,
    int Duration,
    bool Mandatory,
    int SequenceNumber);
