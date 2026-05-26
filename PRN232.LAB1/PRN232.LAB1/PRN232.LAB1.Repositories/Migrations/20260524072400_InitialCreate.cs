using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using PRN232.LAB1.Repositories.Data;

#nullable disable

namespace PRN232.LAB1.Repositories.Migrations;

[DbContext(typeof(LmsDbContext))]
[Migration("20260524072400_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Semester",
            columns: table => new
            {
                SemesterId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SemesterName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Semester", x => x.SemesterId);
            });

        migrationBuilder.CreateTable(
            name: "Student",
            columns: table => new
            {
                StudentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                DateOfBirth = table.Column<DateTime>(type: "datetime", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Student", x => x.StudentId);
            });

        migrationBuilder.CreateTable(
            name: "Subject",
            columns: table => new
            {
                SubjectId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SubjectCode = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                SubjectName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Credit = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Subject", x => x.SubjectId);
            });

        migrationBuilder.CreateTable(
            name: "Course",
            columns: table => new
            {
                CourseId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CourseName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                SemesterId = table.Column<int>(type: "int", nullable: false),
                SubjectId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Course", x => x.CourseId);
                table.ForeignKey(
                    name: "FK_Course_Semester_SemesterId",
                    column: x => x.SemesterId,
                    principalTable: "Semester",
                    principalColumn: "SemesterId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Course_Subject_SubjectId",
                    column: x => x.SubjectId,
                    principalTable: "Subject",
                    principalColumn: "SubjectId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Enrollment",
            columns: table => new
            {
                EnrollmentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<int>(type: "int", nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false),
                EnrollDate = table.Column<DateTime>(type: "datetime", nullable: false),
                Status = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Enrollment", x => x.EnrollmentId);
                table.ForeignKey(
                    name: "FK_Enrollment_Course_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Course",
                    principalColumn: "CourseId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Enrollment_Student_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Student",
                    principalColumn: "StudentId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Course_SemesterId_SubjectId_CourseName",
            table: "Course",
            columns: ["SemesterId", "SubjectId", "CourseName"]);

        migrationBuilder.CreateIndex(
            name: "IX_Course_SubjectId",
            table: "Course",
            column: "SubjectId");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollment_CourseId",
            table: "Enrollment",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_Enrollment_StudentId_CourseId",
            table: "Enrollment",
            columns: ["StudentId", "CourseId"]);

        migrationBuilder.CreateIndex(
            name: "IX_Student_Email",
            table: "Student",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Subject_SubjectCode",
            table: "Subject",
            column: "SubjectCode",
            unique: true);

        SeedData(migrationBuilder);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Enrollment");
        migrationBuilder.DropTable(name: "Course");
        migrationBuilder.DropTable(name: "Student");
        migrationBuilder.DropTable(name: "Semester");
        migrationBuilder.DropTable(name: "Subject");
    }

    private static void SeedData(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            SET IDENTITY_INSERT [Semester] ON;
            INSERT INTO [Semester] ([SemesterId], [SemesterName], [StartDate], [EndDate]) VALUES
            (1, N'Spring 2024', '2024-01-08T00:00:00', '2024-05-12T00:00:00'),
            (2, N'Summer 2024', '2024-05-27T00:00:00', '2024-08-25T00:00:00'),
            (3, N'Fall 2024', '2024-09-03T00:00:00', '2024-12-22T00:00:00'),
            (4, N'Spring 2025', '2025-01-06T00:00:00', '2025-05-11T00:00:00'),
            (5, N'Summer 2025', '2025-05-26T00:00:00', '2025-08-24T00:00:00');
            SET IDENTITY_INSERT [Semester] OFF;
            """);

        migrationBuilder.Sql(
            """
            SET IDENTITY_INSERT [Subject] ON;
            INSERT INTO [Subject] ([SubjectId], [SubjectCode], [SubjectName], [Credit]) VALUES
            (1, 'PRN232', N'Advanced Cross-Platform Application Programming', 3),
            (2, 'PRO192', N'Object-Oriented Programming', 3),
            (3, 'DBI202', N'Database Systems', 3),
            (4, 'SWT301', N'Software Testing', 3),
            (5, 'SWP391', N'Application Development Project', 4),
            (6, 'PRM392', N'Mobile Programming', 3),
            (7, 'CSD201', N'Data Structures and Algorithms', 3),
            (8, 'WED201', N'Web Design', 3),
            (9, 'JPD123', N'Japanese Elementary', 2),
            (10, 'MAS291', N'Statistics and Probability', 3);
            SET IDENTITY_INSERT [Subject] OFF;
            """);

        migrationBuilder.Sql(
            """
            SET IDENTITY_INSERT [Course] ON;
            WITH Numbers AS
            (
                SELECT 1 AS Number
                UNION ALL
                SELECT Number + 1 FROM Numbers WHERE Number < 20
            )
            INSERT INTO [Course] ([CourseId], [CourseName], [SemesterId], [SubjectId])
            SELECT
                Number,
                CONCAT(SubjectCode, ' - Class ', RIGHT(CONCAT('00', Number), 2)),
                ((Number - 1) % 5) + 1,
                ((Number - 1) % 10) + 1
            FROM Numbers
            INNER JOIN [Subject] ON [Subject].[SubjectId] = ((Number - 1) % 10) + 1
            OPTION (MAXRECURSION 0);
            SET IDENTITY_INSERT [Course] OFF;
            """);

        migrationBuilder.Sql(
            """
            SET IDENTITY_INSERT [Student] ON;
            WITH Numbers AS
            (
                SELECT 1 AS Number
                UNION ALL
                SELECT Number + 1 FROM Numbers WHERE Number < 50
            )
            INSERT INTO [Student] ([StudentId], [FullName], [Email], [DateOfBirth])
            SELECT
                Number,
                CONCAT(
                    CHOOSE(((Number - 1) % 10) + 1, 'Nguyen', 'Tran', 'Le', 'Pham', 'Hoang', 'Phan', 'Vu', 'Dang', 'Bui', 'Do'),
                    ' ',
                    CHOOSE(((Number - 1) % 5) + 1, 'Van', 'Thi', 'Minh', 'Quoc', 'Thanh'),
                    ' ',
                    CHOOSE(((Number - 1) % 10) + 1, 'An', 'Binh', 'Chi', 'Dung', 'Giang', 'Hieu', 'Khanh', 'Linh', 'Nam', 'Phuong'),
                    ' ',
                    RIGHT(CONCAT('00', Number), 2)),
                CONCAT('student', RIGHT(CONCAT('000', Number), 3), '@lms.local'),
                DATEFROMPARTS(1999 + (Number % 6), ((Number - 1) % 12) + 1, ((Number - 1) % 25) + 1)
            FROM Numbers
            OPTION (MAXRECURSION 0);
            SET IDENTITY_INSERT [Student] OFF;
            """);

        migrationBuilder.Sql(
            """
            SET IDENTITY_INSERT [Enrollment] ON;
            WITH StudentNumbers AS
            (
                SELECT 1 AS Number
                UNION ALL
                SELECT Number + 1 FROM StudentNumbers WHERE Number < 50
            ),
            Slots AS
            (
                SELECT 0 AS SlotNumber
                UNION ALL
                SELECT SlotNumber + 1 FROM Slots WHERE SlotNumber < 9
            )
            INSERT INTO [Enrollment] ([EnrollmentId], [StudentId], [CourseId], [EnrollDate], [Status])
            SELECT
                ((StudentNumbers.Number - 1) * 10) + Slots.SlotNumber + 1,
                StudentNumbers.Number,
                ((StudentNumbers.Number + (Slots.SlotNumber * 3) - 1) % 20) + 1,
                DATEADD(day, (StudentNumbers.Number * 11 + Slots.SlotNumber * 17) % 450, CAST('2024-01-01T00:00:00' AS datetime)),
                CHOOSE(((StudentNumbers.Number + Slots.SlotNumber) % 3) + 1, 'Active', 'Completed', 'Dropped')
            FROM StudentNumbers
            CROSS JOIN Slots
            OPTION (MAXRECURSION 0);
            SET IDENTITY_INSERT [Enrollment] OFF;
            """);
    }
}
