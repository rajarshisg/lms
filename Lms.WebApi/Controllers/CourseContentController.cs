using Lms.WebApi.Data;
using Lms.WebApi.Dtos;
using Lms.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lms.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseContentController : ControllerBase
{
    private readonly AppDbContext _db;

    public CourseContentController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CourseContentItemDto>> GetById(Guid id)
    {
        var courseContent = await _db.CourseContents
            .AsNoTracking()
            .Where(cc => cc.Id == id)
            .Select(cc => new CourseContentItemDto(cc.Id, cc.Title, cc.Content, cc.Duration, cc.Mandatory, cc.SequenceNumber, cc.CreatedAt, cc.UpdatedAt))
            .FirstOrDefaultAsync();

        if (courseContent is null)
            return NotFound();

        return Ok(courseContent);
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost]
    public async Task<ActionResult<CourseContentItemDto>> Create(CreateCourseContentDto dto)
    {
        if (await _db.Courses.FindAsync(dto.CourseId) is null)
            return BadRequest("Course not found");

        if (await _db.CourseContents.AnyAsync(cc => cc.CourseId == dto.CourseId && cc.SequenceNumber == dto.SequenceNumber))
            return BadRequest("Sequence number already exists for this course");

        var courseContent = new CourseContent
        {
            CourseId = dto.CourseId,
            Title = dto.Title,
            Content = dto.Content,
            Duration = dto.Duration,
            Mandatory = dto.Mandatory,
            SequenceNumber = dto.SequenceNumber,
        };
        _db.CourseContents.Add(courseContent);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = courseContent.Id }, ToDto(courseContent));
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id}")]
    public async Task<ActionResult<CourseContentItemDto>> Update(Guid id, UpdateCourseContentDto dto)
    {
        var courseContent = await _db.CourseContents.FindAsync(id);
        if (courseContent is null)
            return NotFound();

        if (await _db.Courses.FindAsync(dto.CourseId) is null)
            return BadRequest("Course not found");

        if (await _db.CourseContents.AnyAsync(cc =>
                cc.CourseId == dto.CourseId &&
                cc.SequenceNumber == dto.SequenceNumber &&
                cc.Id != id))
            return BadRequest("Sequence number already exists for this course");

        courseContent.CourseId = dto.CourseId;
        courseContent.Title = dto.Title;
        courseContent.Content = dto.Content;
        courseContent.Duration = dto.Duration;
        courseContent.Mandatory = dto.Mandatory;
        courseContent.SequenceNumber = dto.SequenceNumber;
        courseContent.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(ToDto(courseContent));
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var courseContent = await _db.CourseContents.FindAsync(id);
        if (courseContent is null)
            return NotFound();

        _db.CourseContents.Remove(courseContent);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static CourseContentItemDto ToDto(CourseContent courseContent) =>
        new(
            courseContent.Id,
            courseContent.Title,
            courseContent.Content,
            courseContent.Duration,
            courseContent.Mandatory,
            courseContent.SequenceNumber,
            courseContent.CreatedAt,
            courseContent.UpdatedAt);
}
