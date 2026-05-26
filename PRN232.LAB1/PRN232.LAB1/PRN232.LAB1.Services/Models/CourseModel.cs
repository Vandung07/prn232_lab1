namespace PRN232.LAB1.Services.Models;

public sealed class CourseModel
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int SemesterId { get; set; }
    public int SubjectId { get; set; }
    public SemesterModel? Semester { get; set; }
    public SubjectModel? Subject { get; set; }
    public IReadOnlyList<EnrollmentModel>? Enrollments { get; set; }
}
