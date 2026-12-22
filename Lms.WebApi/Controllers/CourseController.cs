using Lms.WebApi.Data;
using Lms.WebApi.Dtos;
using Lms.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lms.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
    private readonly AppDbContext _db;

    public CourseController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseListItemDto>>> GetAll()
    {
        var courses = await _db.Courses
            .AsNoTracking()
            .OrderBy(c => c.Title)
            .Select(c => new CourseListItemDto(c.Id, c.Title, c.Description, c.CreatedAt, c.UpdatedAt))
            .ToListAsync();
        return Ok(courses);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDetailsDto>> GetById(Guid id)
    {
        var course = await _db.Courses
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CourseDetailsDto(
                c.Id,
                c.Title,
                c.Description,
                c.CreatedAt,
                c.UpdatedAt,
                c.Contents
                    .OrderBy(cc => cc.SequenceNumber)
                    .Select(cc => new CourseContentItemDto(
                        cc.Id,
                        cc.Title,
                        cc.Content,
                        cc.Duration,
                        cc.Mandatory,
                        cc.SequenceNumber,
                        cc.CreatedAt,
                        cc.UpdatedAt))
                    .ToList()))
            .FirstOrDefaultAsync();

        if (course is null)
            return NotFound();

        return Ok(course);
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost]
    public async Task<ActionResult<CourseDetailsDto>> Create(CreateCourseDto dto)
    {
        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
        };
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        var result = new CourseDetailsDto(
            course.Id,
            course.Title,
            course.Description,
            course.CreatedAt,
            course.UpdatedAt,
            []);
        return CreatedAtAction(nameof(GetById), new { id = course.Id }, result);
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id}")]
    public async Task<ActionResult<CourseDetailsDto>> Update(Guid id, UpdateCourseDto dto)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course is null)
            return NotFound();

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return await GetById(id);
    }

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course is null)
            return NotFound();

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}