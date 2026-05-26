namespace PRN232.LAB1.API.Models.Responses;

public sealed class CourseResponse
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int SemesterId { get; set; }
    public int SubjectId { get; set; }
    public SemesterResponse? Semester { get; set; }
    public SubjectResponse? Subject { get; set; }
    public IReadOnlyList<EnrollmentResponse>? Enrollments { get; set; }
}
