using Lms.WebApi.Data;
using Lms.WebApi.Dtos;
using Lms.WebApi.Extensions;
using Lms.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lms.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseContentProgressController : ControllerBase
{
    private readonly AppDbContext _db;

    public CourseContentProgressController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<GetCourseContentProgressDto>> Create(CreateCourseContentProgressDto dto)
    {
        var userId = User.GetUserId();

        var enrollment = await _db.Enrollments
            .FirstOrDefaultAsync(e => e.Id == dto.EnrollmentId && e.UserId == userId);
        if (enrollment is null)
            return BadRequest("Enrollment not found");

        var courseContent = await _db.CourseContents.FindAsync(dto.CourseContentId);
        if (courseContent is null)
            return BadRequest("Course content not found");

        if (courseContent.CourseId != enrollment.CourseId)
            return BadRequest("Course content does not belong to the enrolled course");

        if (await _db.CourseContentProgresses.AnyAsync(cp =>
                cp.CourseContentId == dto.CourseContentId && cp.EnrollmentId == dto.EnrollmentId))
            return BadRequest("Progress already exists for this enrollment and course content");

        var courseContentProgress = new CourseContentProgress
        {
            CourseContentId = dto.CourseContentId,
            EnrollmentId = dto.EnrollmentId,
            Status = dto.Status,
            CompletedAt = dto.Status == CourseContentProgressStatus.Completed ? DateTime.UtcNow : null
        };

        _db.CourseContentProgresses.Add(courseContentProgress);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = courseContentProgress.Id }, ToDto(courseContentProgress));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetCourseContentProgressDto>> GetById(Guid id)
    {
        var userId = User.GetUserId();

        var courseContentProgress = await _db.CourseContentProgresses
            .AsNoTracking()
            .FirstOrDefaultAsync(cp => cp.Id == id && cp.Enrollment.UserId == userId);

        if (courseContentProgress is null)
            return NotFound();

        return Ok(ToDto(courseContentProgress));
    }

    [HttpGet]
    public async Task<ActionResult<GetCourseContentProgressDto>> GetByEnrollmentAndContent(
        [FromQuery] Guid enrollmentId,
        [FromQuery] Guid courseContentId)
    {
        var userId = User.GetUserId();

        var courseContentProgress = await _db.CourseContentProgresses
            .AsNoTracking()
            .FirstOrDefaultAsync(cp =>
                cp.EnrollmentId == enrollmentId &&
                cp.CourseContentId == courseContentId &&
                cp.Enrollment.UserId == userId);

        if (courseContentProgress is null)
            return NotFound();

        return Ok(ToDto(courseContentProgress));
    }

    [HttpGet("me/course/{courseId}")]
    public async Task<ActionResult<IEnumerable<GetCourseContentProgressDto>>> GetMineByCourse(Guid courseId)
    {
        var userId = User.GetUserId();

        var enrollment = await _db.Enrollments
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

        if (enrollment is null)
            return NotFound("Enrollment not found for this user and course");

        var progresses = await _db.CourseContentProgresses
            .AsNoTracking()
            .Where(cp => cp.EnrollmentId == enrollment.Id)
            .OrderBy(cp => cp.CourseContent.SequenceNumber)
            .Select(cp => new GetCourseContentProgressDto(
                cp.Id,
                cp.CourseContentId,
                cp.EnrollmentId,
                cp.Status,
                cp.CreatedAt,
                cp.UpdatedAt,
                cp.CompletedAt))
            .ToListAsync();

        return Ok(progresses);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<GetCourseContentProgressDto>> Update(Guid id, UpdateCourseContentProgressDto dto)
    {
        var userId = User.GetUserId();

        var courseContentProgress = await _db.CourseContentProgresses
            .FirstOrDefaultAsync(cp => cp.Id == id && cp.Enrollment.UserId == userId);
        if (courseContentProgress is null)
            return NotFound();

        courseContentProgress.Status = dto.Status;
        courseContentProgress.UpdatedAt = DateTime.UtcNow;

        if (dto.Status == CourseContentProgressStatus.Completed)
        {
            courseContentProgress.CompletedAt ??= DateTime.UtcNow;
        }
        else
        {
            courseContentProgress.CompletedAt = null;
        }

        await _db.SaveChangesAsync();

        return Ok(ToDto(courseContentProgress));
    }

    private static GetCourseContentProgressDto ToDto(CourseContentProgress courseContentProgress) =>
        new(
            courseContentProgress.Id,
            courseContentProgress.CourseContentId,
            courseContentProgress.EnrollmentId,
            courseContentProgress.Status,
            courseContentProgress.CreatedAt,
            courseContentProgress.UpdatedAt,
            courseContentProgress.CompletedAt
        );
}
