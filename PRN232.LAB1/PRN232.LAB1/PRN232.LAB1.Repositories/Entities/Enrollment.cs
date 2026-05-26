namespace PRN232.LAB1.Repositories.Entities;

public sealed class Enrollment
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollDate { get; set; }
    public string Status { get; set; } = string.Empty;

    public Student? Student { get; set; }
    public Course? Course { get; set; }
}
