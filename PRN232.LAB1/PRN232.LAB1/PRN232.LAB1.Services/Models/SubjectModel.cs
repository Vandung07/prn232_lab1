namespace PRN232.LAB1.Services.Models;

public sealed class SubjectModel
{
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int Credit { get; set; }
    public IReadOnlyList<CourseModel>? Courses { get; set; }
}
