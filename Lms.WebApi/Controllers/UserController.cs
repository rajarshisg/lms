using Lms.WebApi.Data;
using Lms.WebApi.Dtos;
using Lms.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lms.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<GetUserDto>> Create(CreateUserDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
            return BadRequest("Email already exists");

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Role = dto.Role,
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var result = ToDto(user);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GetUserDto>>> GetAll()
    {
        var users = await _db.Users
            .AsNoTracking()
            .OrderBy(u => u.Name)
            .Select(u => new GetUserDto(u.Id, u.Name, u.Email, u.Role, u.CreatedAt, u.UpdatedAt))
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetUserDto>> GetById(Guid id)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new GetUserDto(u.Id, u.Name, u.Email, u.Role, u.CreatedAt, u.UpdatedAt))
            .FirstOrDefaultAsync();

        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<GetUserDto>> Update(Guid id, UpdateUserDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
            return NotFound();

        if (await _db.Users.AnyAsync(u => u.Email == dto.Email && u.Id != id))
            return BadRequest("Email already exists");

        user.Name = dto.Name;
        user.Email = dto.Email;
        user.Role = dto.Role;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(ToDto(user));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
            return NotFound();

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static GetUserDto ToDto(User user) =>
        new(user.Id, user.Name, user.Email, user.Role, user.CreatedAt, user.UpdatedAt);
}
