using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using PRN232.LAB1.Repositories.Data;

#nullable disable

namespace PRN232.LAB1.Repositories.Migrations;

[DbContext(typeof(LmsDbContext))]
partial class LmsDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.2")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Course", entity =>
        {
            entity.Property<int>("CourseId")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(entity.Property<int>("CourseId"));

            entity.Property<string>("CourseName")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            entity.Property<int>("SemesterId")
                .HasColumnType("int");

            entity.Property<int>("SubjectId")
                .HasColumnType("int");

            entity.HasKey("CourseId");
            entity.HasIndex("SemesterId", "SubjectId", "CourseName");
            entity.HasIndex("SubjectId");
            entity.ToTable("Course");
        });

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Enrollment", entity =>
        {
            entity.Property<int>("EnrollmentId")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(entity.Property<int>("EnrollmentId"));

            entity.Property<int>("CourseId")
                .HasColumnType("int");

            entity.Property<DateTime>("EnrollDate")
                .HasColumnType("datetime");

            entity.Property<string>("Status")
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(20)
                .HasColumnType("varchar(20)");

            entity.Property<int>("StudentId")
                .HasColumnType("int");

            entity.HasKey("EnrollmentId");
            entity.HasIndex("CourseId");
            entity.HasIndex("StudentId", "CourseId");
            entity.ToTable("Enrollment");
        });

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Semester", entity =>
        {
            entity.Property<int>("SemesterId")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(entity.Property<int>("SemesterId"));

            entity.Property<DateTime>("EndDate")
                .HasColumnType("datetime");

            entity.Property<string>("SemesterName")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            entity.Property<DateTime>("StartDate")
                .HasColumnType("datetime");

            entity.HasKey("SemesterId");
            entity.ToTable("Semester");
        });

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Student", entity =>
        {
            entity.Property<int>("StudentId")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(entity.Property<int>("StudentId"));

            entity.Property<DateTime>("DateOfBirth")
                .HasColumnType("datetime");

            entity.Property<string>("Email")
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            entity.Property<string>("FullName")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            entity.HasKey("StudentId");
            entity.HasIndex("Email").IsUnique();
            entity.ToTable("Student");
        });

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Subject", entity =>
        {
            entity.Property<int>("SubjectId")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(entity.Property<int>("SubjectId"));

            entity.Property<int>("Credit")
                .HasColumnType("int");

            entity.Property<string>("SubjectCode")
                .IsRequired()
                .IsUnicode(false)
                .HasMaxLength(20)
                .HasColumnType("varchar(20)");

            entity.Property<string>("SubjectName")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");

            entity.HasKey("SubjectId");
            entity.HasIndex("SubjectCode").IsUnique();
            entity.ToTable("Subject");
        });

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Course", entity =>
        {
            entity.HasOne("PRN232.LAB1.Repositories.Entities.Semester", "Semester")
                .WithMany("Courses")
                .HasForeignKey("SemesterId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.HasOne("PRN232.LAB1.Repositories.Entities.Subject", "Subject")
                .WithMany("Courses")
                .HasForeignKey("SubjectId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.Navigation("Semester");
            entity.Navigation("Subject");
        });

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Enrollment", entity =>
        {
            entity.HasOne("PRN232.LAB1.Repositories.Entities.Course", "Course")
                .WithMany("Enrollments")
                .HasForeignKey("CourseId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.HasOne("PRN232.LAB1.Repositories.Entities.Student", "Student")
                .WithMany("Enrollments")
                .HasForeignKey("StudentId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.Navigation("Course");
            entity.Navigation("Student");
        });

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Course", entity =>
        {
            entity.Navigation("Enrollments");
        });

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Semester", entity =>
        {
            entity.Navigation("Courses");
        });

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Student", entity =>
        {
            entity.Navigation("Enrollments");
        });

        modelBuilder.Entity("PRN232.LAB1.Repositories.Entities.Subject", entity =>
        {
            entity.Navigation("Courses");
        });
#pragma warning restore 612, 618
    }
}
