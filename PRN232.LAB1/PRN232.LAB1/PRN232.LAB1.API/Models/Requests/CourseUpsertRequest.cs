namespace PRN232.LAB1.API.Models.Requests;

public sealed class CourseUpsertRequest
{
    public string CourseName { get; set; } = string.Empty;
    public int SemesterId { get; set; }
    public int SubjectId { get; set; }
}
