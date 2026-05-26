namespace PRN232.LAB1.Services.Models;

public sealed class SemesterModel
{
    public int SemesterId { get; set; }
    public string SemesterName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public IReadOnlyList<CourseModel>? Courses { get; set; }
}
