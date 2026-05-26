namespace PRN232.LAB1.API.Models.Requests;

public sealed class SemesterUpsertRequest
{
    public string SemesterName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
