using PRN232.LAB1.Repositories.Entities;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Helpers;

internal static class ModelMapper
{
    public static SemesterModel ToSemesterModel(Semester semester, bool includeCourses = false)
    {
        return new SemesterModel
        {
            SemesterId = semester.SemesterId,
            SemesterName = semester.SemesterName,
            StartDate = semester.StartDate,
            EndDate = semester.EndDate,
            Courses = includeCourses
                ? semester.Courses.OrderBy(course => course.CourseId)
                    .Select(course => ToCourseModel(course, includeSubject: true))
                    .ToArray()
                : null
        };
    }

    public static SubjectModel ToSubjectModel(Subject subject, bool includeCourses = false)
    {
        return new SubjectModel
        {
            SubjectId = subject.SubjectId,
            SubjectCode = subject.SubjectCode,
            SubjectName = subject.SubjectName,
            Credit = subject.Credit,
            Courses = includeCourses
                ? subject.Courses.OrderBy(course => course.CourseId)
                    .Select(course => ToCourseModel(course, includeSemester: true))
                    .ToArray()
                : null
        };
    }

    public static CourseModel ToCourseModel(
        Course course,
        bool includeSemester = false,
        bool includeSubject = false,
        bool includeEnrollments = false,
        bool includeEnrollmentStudents = false)
    {
        return new CourseModel
        {
            CourseId = course.CourseId,
            CourseName = course.CourseName,
            SemesterId = course.SemesterId,
            SubjectId = course.SubjectId,
            Semester = includeSemester && course.Semester is not null ? ToSemesterModel(course.Semester) : null,
            Subject = includeSubject && course.Subject is not null ? ToSubjectModel(course.Subject) : null,
            Enrollments = includeEnrollments
                ? course.Enrollments.OrderBy(enrollment => enrollment.EnrollmentId)
                    .Select(enrollment => ToEnrollmentModel(enrollment, includeStudent: includeEnrollmentStudents))
                    .ToArray()
                : null
        };
    }

    public static StudentModel ToStudentModel(
        Student student,
        bool includeEnrollments = false,
        bool includeEnrollmentCourses = false)
    {
        return new StudentModel
        {
            StudentId = student.StudentId,
            FullName = student.FullName,
            Email = student.Email,
            DateOfBirth = student.DateOfBirth,
            Enrollments = includeEnrollments
                ? student.Enrollments.OrderBy(enrollment => enrollment.EnrollmentId)
                    .Select(enrollment => ToEnrollmentModel(
                        enrollment,
                        includeCourse: includeEnrollmentCourses,
                        includeCourseDetails: includeEnrollmentCourses))
                    .ToArray()
                : null
        };
    }

    public static EnrollmentModel ToEnrollmentModel(
        Enrollment enrollment,
        bool includeStudent = false,
        bool includeCourse = false,
        bool includeCourseDetails = false)
    {
        return new EnrollmentModel
        {
            EnrollmentId = enrollment.EnrollmentId,
            StudentId = enrollment.StudentId,
            CourseId = enrollment.CourseId,
            EnrollDate = enrollment.EnrollDate,
            Status = enrollment.Status,
            Student = includeStudent && enrollment.Student is not null ? ToStudentModel(enrollment.Student) : null,
            Course = includeCourse && enrollment.Course is not null
                ? ToCourseModel(
                    enrollment.Course,
                    includeSemester: includeCourseDetails,
                    includeSubject: includeCourseDetails)
                : null
        };
    }
}
