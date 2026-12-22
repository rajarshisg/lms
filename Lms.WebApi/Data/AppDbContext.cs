using Lms.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Lms.WebApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseContent> CourseContents => Set<CourseContent>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<CourseContentProgress> CourseContentProgresses => Set<CourseContentProgress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<CourseContent>(entity =>
        {
            entity.HasIndex(cc => new { cc.CourseId, cc.SequenceNumber }).IsUnique();
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.CourseId }).IsUnique();
        });

        modelBuilder.Entity<CourseContentProgress>(entity =>
        {
            entity.HasIndex(cp => new { cp.CourseContentId, cp.EnrollmentId }).IsUnique();
            entity.HasOne(cp => cp.CourseContent)
                .WithMany()
                .HasForeignKey(cp => cp.CourseContentId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
