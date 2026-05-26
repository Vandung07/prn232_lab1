using Microsoft.EntityFrameworkCore;
using PRN232.LAB1.Repositories.Entities;

namespace PRN232.LAB1.Repositories.Data;

public sealed class LmsDbContext(DbContextOptions<LmsDbContext> options) : DbContext(options)
{
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Semester>(entity =>
        {
            entity.ToTable("Semester");
            entity.HasKey(semester => semester.SemesterId);
            entity.Property(semester => semester.SemesterName).HasMaxLength(100).IsRequired();
            entity.Property(semester => semester.StartDate).HasColumnType("datetime");
            entity.Property(semester => semester.EndDate).HasColumnType("datetime");
            entity.HasData(LmsSeedData.Semesters);
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.ToTable("Subject");
            entity.HasKey(subject => subject.SubjectId);
            entity.Property(subject => subject.SubjectCode).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.Property(subject => subject.SubjectName).HasMaxLength(100).IsRequired();
            entity.Property(subject => subject.Credit).IsRequired();
            entity.HasIndex(subject => subject.SubjectCode).IsUnique();
            entity.HasData(LmsSeedData.Subjects);
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Course");
            entity.HasKey(course => course.CourseId);
            entity.Property(course => course.CourseName).HasMaxLength(100).IsRequired();
            entity.HasOne(course => course.Semester)
                .WithMany(semester => semester.Courses)
                .HasForeignKey(course => course.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(course => course.Subject)
                .WithMany(subject => subject.Courses)
                .HasForeignKey(course => course.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(course => new { course.SemesterId, course.SubjectId, course.CourseName });
            entity.HasData(LmsSeedData.Courses);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");
            entity.HasKey(student => student.StudentId);
            entity.Property(student => student.FullName).HasMaxLength(100).IsRequired();
            entity.Property(student => student.Email).HasMaxLength(100).IsUnicode(false).IsRequired();
            entity.Property(student => student.DateOfBirth).HasColumnType("datetime");
            entity.HasIndex(student => student.Email).IsUnique();
            entity.HasData(LmsSeedData.Students);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.ToTable("Enrollment");
            entity.HasKey(enrollment => enrollment.EnrollmentId);
            entity.Property(enrollment => enrollment.EnrollDate).HasColumnType("datetime");
            entity.Property(enrollment => enrollment.Status).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.HasOne(enrollment => enrollment.Student)
                .WithMany(student => student.Enrollments)
                .HasForeignKey(enrollment => enrollment.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(enrollment => enrollment.Course)
                .WithMany(course => course.Enrollments)
                .HasForeignKey(enrollment => enrollment.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(enrollment => new { enrollment.StudentId, enrollment.CourseId });
            entity.HasData(LmsSeedData.Enrollments);
        });
    }
}
