using Lms.WebApi.Models;

namespace Lms.WebApi.Dtos;

public record UpdateUserDto(string Name, string Email, UserRole Role);
public record GetUserDto(Guid Id, string Name, string Email, UserRole Role, DateTime CreatedAt, DateTime UpdatedAt);
