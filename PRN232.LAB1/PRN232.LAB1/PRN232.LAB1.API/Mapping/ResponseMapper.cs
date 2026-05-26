using PRN232.LAB1.API.Models.Responses;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.API.Mapping;

public static class ResponseMapper
{
    public static SemesterResponse ToResponse(this SemesterModel model)
    {
        return new SemesterResponse
        {
            SemesterId = model.SemesterId,
            SemesterName = model.SemesterName,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Courses = model.Courses?.Select(course => course.ToResponse()).ToArray()
        };
    }

    public static SubjectResponse ToResponse(this SubjectModel model)
    {
        return new SubjectResponse
        {
            SubjectId = model.SubjectId,
            SubjectCode = model.SubjectCode,
            SubjectName = model.SubjectName,
            Credit = model.Credit,
            Courses = model.Courses?.Select(course => course.ToResponse()).ToArray()
        };
    }

    public static CourseResponse ToResponse(this CourseModel model)
    {
        return new CourseResponse
        {
            CourseId = model.CourseId,
            CourseName = model.CourseName,
            SemesterId = model.SemesterId,
            SubjectId = model.SubjectId,
            Semester = model.Semester?.ToResponse(),
            Subject = model.Subject?.ToResponse(),
            Enrollments = model.Enrollments?.Select(enrollment => enrollment.ToResponse()).ToArray()
        };
    }

    public static StudentResponse ToResponse(this StudentModel model)
    {
        return new StudentResponse
        {
            StudentId = model.StudentId,
            FullName = model.FullName,
            Email = model.Email,
            DateOfBirth = model.DateOfBirth,
            Enrollments = model.Enrollments?.Select(enrollment => enrollment.ToResponse()).ToArray()
        };
    }

    public static EnrollmentResponse ToResponse(this EnrollmentModel model)
    {
        return new EnrollmentResponse
        {
            EnrollmentId = model.EnrollmentId,
            StudentId = model.StudentId,
            CourseId = model.CourseId,
            EnrollDate = model.EnrollDate,
            Status = model.Status,
            Student = model.Student?.ToResponse(),
            Course = model.Course?.ToResponse()
        };
    }
}
