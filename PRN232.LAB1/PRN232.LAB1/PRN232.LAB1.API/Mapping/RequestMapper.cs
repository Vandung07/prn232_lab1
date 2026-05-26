using PRN232.LAB1.API.Models.Requests;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.API.Mapping;

public static class RequestMapper
{
    public static SemesterModel ToModel(this SemesterUpsertRequest request)
    {
        return new SemesterModel
        {
            SemesterName = request.SemesterName,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };
    }

    public static SubjectModel ToModel(this SubjectUpsertRequest request)
    {
        return new SubjectModel
        {
            SubjectCode = request.SubjectCode,
            SubjectName = request.SubjectName,
            Credit = request.Credit
        };
    }

    public static CourseModel ToModel(this CourseUpsertRequest request)
    {
        return new CourseModel
        {
            CourseName = request.CourseName,
            SemesterId = request.SemesterId,
            SubjectId = request.SubjectId
        };
    }

    public static StudentModel ToModel(this StudentUpsertRequest request)
    {
        return new StudentModel
        {
            FullName = request.FullName,
            Email = request.Email,
            DateOfBirth = request.DateOfBirth
        };
    }

    public static EnrollmentModel ToModel(this EnrollmentUpsertRequest request)
    {
        return new EnrollmentModel
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            EnrollDate = request.EnrollDate,
            Status = request.Status
        };
    }
}
