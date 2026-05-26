using PRN232.LAB1.Repositories.Entities;

namespace PRN232.LAB1.Repositories.Data;

internal static class LmsSeedData
{
    public static IReadOnlyList<Semester> Semesters =>
    [
        new() { SemesterId = 1, SemesterName = "Spring 2024", StartDate = new DateTime(2024, 1, 8), EndDate = new DateTime(2024, 5, 12) },
        new() { SemesterId = 2, SemesterName = "Summer 2024", StartDate = new DateTime(2024, 5, 27), EndDate = new DateTime(2024, 8, 25) },
        new() { SemesterId = 3, SemesterName = "Fall 2024", StartDate = new DateTime(2024, 9, 3), EndDate = new DateTime(2024, 12, 22) },
        new() { SemesterId = 4, SemesterName = "Spring 2025", StartDate = new DateTime(2025, 1, 6), EndDate = new DateTime(2025, 5, 11) },
        new() { SemesterId = 5, SemesterName = "Summer 2025", StartDate = new DateTime(2025, 5, 26), EndDate = new DateTime(2025, 8, 24) }
    ];

    public static IReadOnlyList<Subject> Subjects =>
    [
        new() { SubjectId = 1, SubjectCode = "PRN232", SubjectName = "Advanced Cross-Platform Application Programming", Credit = 3 },
        new() { SubjectId = 2, SubjectCode = "PRO192", SubjectName = "Object-Oriented Programming", Credit = 3 },
        new() { SubjectId = 3, SubjectCode = "DBI202", SubjectName = "Database Systems", Credit = 3 },
        new() { SubjectId = 4, SubjectCode = "SWT301", SubjectName = "Software Testing", Credit = 3 },
        new() { SubjectId = 5, SubjectCode = "SWP391", SubjectName = "Application Development Project", Credit = 4 },
        new() { SubjectId = 6, SubjectCode = "PRM392", SubjectName = "Mobile Programming", Credit = 3 },
        new() { SubjectId = 7, SubjectCode = "CSD201", SubjectName = "Data Structures and Algorithms", Credit = 3 },
        new() { SubjectId = 8, SubjectCode = "WED201", SubjectName = "Web Design", Credit = 3 },
        new() { SubjectId = 9, SubjectCode = "JPD123", SubjectName = "Japanese Elementary", Credit = 2 },
        new() { SubjectId = 10, SubjectCode = "MAS291", SubjectName = "Statistics and Probability", Credit = 3 }
    ];

    public static IReadOnlyList<Course> Courses
    {
        get
        {
            var courses = new List<Course>();

            for (var i = 1; i <= 20; i++)
            {
                var subject = Subjects[(i - 1) % Subjects.Count];
                courses.Add(new Course
                {
                    CourseId = i,
                    CourseName = $"{subject.SubjectCode} - Class {i:00}",
                    SubjectId = subject.SubjectId,
                    SemesterId = ((i - 1) % Semesters.Count) + 1
                });
            }

            return courses;
        }
    }

    public static IReadOnlyList<Student> Students
    {
        get
        {
            var familyNames = new[] { "Nguyen", "Tran", "Le", "Pham", "Hoang", "Phan", "Vu", "Dang", "Bui", "Do" };
            var middleNames = new[] { "Van", "Thi", "Minh", "Quoc", "Thanh" };
            var givenNames = new[] { "An", "Binh", "Chi", "Dung", "Giang", "Hieu", "Khanh", "Linh", "Nam", "Phuong" };
            var students = new List<Student>();

            for (var i = 1; i <= 50; i++)
            {
                students.Add(new Student
                {
                    StudentId = i,
                    FullName = $"{familyNames[(i - 1) % familyNames.Length]} {middleNames[(i - 1) % middleNames.Length]} {givenNames[(i - 1) % givenNames.Length]} {i:00}",
                    Email = $"student{i:000}@lms.local",
                    DateOfBirth = new DateTime(1999 + (i % 6), ((i - 1) % 12) + 1, ((i - 1) % 25) + 1)
                });
            }

            return students;
        }
    }

    public static IReadOnlyList<Enrollment> Enrollments
    {
        get
        {
            var statuses = new[] { "Active", "Completed", "Dropped" };
            var enrollments = new List<Enrollment>();
            var enrollmentId = 1;

            for (var studentId = 1; studentId <= 50; studentId++)
            {
                for (var slot = 0; slot < 10; slot++)
                {
                    enrollments.Add(new Enrollment
                    {
                        EnrollmentId = enrollmentId++,
                        StudentId = studentId,
                        CourseId = ((studentId + (slot * 3) - 1) % 20) + 1,
                        EnrollDate = new DateTime(2024, 1, 1).AddDays((studentId * 11 + slot * 17) % 450),
                        Status = statuses[(studentId + slot) % statuses.Length]
                    });
                }
            }

            return enrollments;
        }
    }
}
