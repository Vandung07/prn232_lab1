namespace PRN232.LAB1.API.Models.Requests;

public sealed class StudentUpsertRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
}
