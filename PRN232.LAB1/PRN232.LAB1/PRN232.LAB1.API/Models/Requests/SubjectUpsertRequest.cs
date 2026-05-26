namespace PRN232.LAB1.API.Models.Requests;

public sealed class SubjectUpsertRequest
{
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int Credit { get; set; }
}
