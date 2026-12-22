using Lms.WebApi.Data;
using Lms.WebApi.Dtos;
using Lms.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lms.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseEnrollmentController : ControllerBase
{
    private readonly AppDbContext _db;

    public CourseEnrollmentController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<GetCourseEnrollmentDto>> Create(CreateCourseEnrollmentDto dto)
    {
        if (await _db.Courses.FindAsync(dto.CourseId) is null)
            return BadRequest("Course not found");

        if (await _db.Users.FindAsync(dto.UserId) is null)
            return BadRequest("User not found");

        if (await _db.Enrollments.AnyAsync(e => e.CourseId == dto.CourseId && e.UserId == dto.UserId))
            return BadRequest("Course enrollment already exists");

        var enrollment = new Enrollment
        {
            CourseId = dto.CourseId,
            UserId = dto.UserId,
            IsCompleted = false,
            EnrolledAt = DateTime.UtcNow,
        };

        _db.Enrollments.Add(enrollment);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = enrollment.Id }, ToDto(enrollment));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetCourseEnrollmentDto>> GetById(Guid id)
    {
        var enrollment = await _db.Enrollments
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new GetCourseEnrollmentDto(e.Id, e.CourseId, e.UserId, e.IsCompleted, e.EnrolledAt, e.CompletedAt))
            .FirstOrDefaultAsync();

        if (enrollment is null)
            return NotFound();

        return Ok(enrollment);
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<GetCourseEnrollmentDto>>> GetByUserId(Guid userId)
    {
        if (await _db.Users.FindAsync(userId) is null)
            return NotFound("User not found");

        var enrollments = await _db.Enrollments
            .AsNoTracking()
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.EnrolledAt)
            .Select(e => new GetCourseEnrollmentDto(e.Id, e.CourseId, e.UserId, e.IsCompleted, e.EnrolledAt, e.CompletedAt))
            .ToListAsync();

        return Ok(enrollments);
    }

    [HttpGet("course/{courseId}")]
    public async Task<ActionResult<IEnumerable<GetCourseEnrollmentDto>>> GetByCourseId(Guid courseId)
    {
        if (await _db.Courses.FindAsync(courseId) is null)
            return NotFound("Course not found");

        var enrollments = await _db.Enrollments
            .AsNoTracking()
            .Where(e => e.CourseId == courseId)
            .OrderByDescending(e => e.EnrolledAt)
            .Select(e => new GetCourseEnrollmentDto(e.Id, e.CourseId, e.UserId, e.IsCompleted, e.EnrolledAt, e.CompletedAt))
            .ToListAsync();

        return Ok(enrollments);
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<GetCourseEnrollmentDto>> Complete(Guid id)
    {
        var enrollment = await _db.Enrollments.FindAsync(id);
        if (enrollment is null)
            return NotFound();

        if (enrollment.IsCompleted)
            return BadRequest("Enrollment is already completed");

        enrollment.IsCompleted = true;
        enrollment.Status = CourseContentProgressStatus.Completed;
        enrollment.CompletedAt = DateTime.UtcNow;
        enrollment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(ToDto(enrollment));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var enrollment = await _db.Enrollments.FindAsync(id);
        if (enrollment is null)
            return NotFound();

        _db.Enrollments.Remove(enrollment);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static GetCourseEnrollmentDto ToDto(Enrollment enrollment) =>
        new(enrollment.Id, enrollment.CourseId, enrollment.UserId, enrollment.IsCompleted, enrollment.EnrolledAt, enrollment.CompletedAt);
}
