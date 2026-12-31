using CourseRegistration.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistration.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Courses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.TeacherName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.DayOfWeek).HasMaxLength(20).IsRequired();
            entity.Property(e => e.StartTime).HasColumnType("time(0)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        });

        modelBuilder.Entity<Registration>(entity =>
        {
            entity.ToTable("Registrations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.RegisteredAt).HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(e => e.Course)
                  .WithMany(c => c.Registrations)
                  .HasForeignKey(e => e.CourseId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
