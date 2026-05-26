using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PRN232.LAB1.Repositories.Entities;
using PRN232.LAB1.Repositories.Interfaces;
using PRN232.LAB1.Services.Exceptions;
using PRN232.LAB1.Services.Helpers;
using PRN232.LAB1.Services.Interfaces;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Services;

public sealed class CourseService(
    IRepository<Course> courses,
    IRepository<Semester> semesters,
    IRepository<Subject> subjects,
    IUnitOfWork unitOfWork) : ICourseService
{
    private static readonly IReadOnlyDictionary<string, Expression<Func<Course, object>>> SortFields =
        new Dictionary<string, Expression<Func<Course, object>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["courseId"] = course => course.CourseId,
            ["courseName"] = course => course.CourseName,
            ["semesterId"] = course => course.SemesterId,
            ["semesterName"] = course => course.Semester!.SemesterName,
            ["subjectId"] = course => course.SubjectId,
            ["subjectCode"] = course => course.Subject!.SubjectCode,
            ["subjectName"] = course => course.Subject!.SubjectName
        };

    public Task<PagedResultModel<CourseModel>> GetCoursesAsync(
        ResourceQueryModel queryModel,
        CancellationToken cancellationToken = default)
    {
        var includeSemester = queryModel.HasExpand("semester");
        var includeSubject = queryModel.HasExpand("subject");
        var includeEnrollments = queryModel.HasExpand("enrollments");
        var query = courses.Query().AsNoTracking();

        if (includeSemester)
        {
            query = query.Include(course => course.Semester);
        }

        if (includeSubject)
        {
            query = query.Include(course => course.Subject);
        }

        if (includeEnrollments)
        {
            query = query.Include(course => course.Enrollments)
                .ThenInclude(enrollment => enrollment.Student);
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Search))
        {
            var keyword = queryModel.Search.Trim();
            query = query.Where(course =>
                course.CourseName.Contains(keyword) ||
                course.Semester!.SemesterName.Contains(keyword) ||
                course.Subject!.SubjectCode.Contains(keyword) ||
                course.Subject.SubjectName.Contains(keyword));
        }

        query = query.ApplySorting(queryModel.Sort, SortFields, "courseId");
        return query.ToPagedResultAsync(
            queryModel,
            course => ModelMapper.ToCourseModel(course, includeSemester, includeSubject, includeEnrollments, includeEnrollmentStudents: true),
            cancellationToken);
    }

    public async Task<CourseModel> GetCourseByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await courses.Query()
            .AsNoTracking()
            .Include(item => item.Semester)
            .Include(item => item.Subject)
            .Include(item => item.Enrollments)
            .ThenInclude(enrollment => enrollment.Student)
            .FirstOrDefaultAsync(item => item.CourseId == id, cancellationToken);

        return course is null
            ? throw new NotFoundException($"Course with id {id} was not found.")
            : ModelMapper.ToCourseModel(course, includeSemester: true, includeSubject: true, includeEnrollments: true, includeEnrollmentStudents: true);
    }

    public async Task<CourseModel> CreateCourseAsync(CourseModel model, CancellationToken cancellationToken = default)
    {
        await ValidateCourseAsync(model, cancellationToken);

        var entity = new Course
        {
            CourseName = model.CourseName.Trim(),
            SemesterId = model.SemesterId,
            SubjectId = model.SubjectId
        };

        await courses.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetCourseByIdAsync(entity.CourseId, cancellationToken);
    }

    public async Task<CourseModel> UpdateCourseAsync(int id, CourseModel model, CancellationToken cancellationToken = default)
    {
        await ValidateCourseAsync(model, cancellationToken);

        var entity = await courses.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Course with id {id} was not found.");

        entity.CourseName = model.CourseName.Trim();
        entity.SemesterId = model.SemesterId;
        entity.SubjectId = model.SubjectId;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetCourseByIdAsync(id, cancellationToken);
    }

    public async Task DeleteCourseAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await courses.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Course with id {id} was not found.");

        courses.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidateCourseAsync(CourseModel model, CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(model.CourseName))
        {
            errors.Add("CourseName is required.");
        }

        if (!await semesters.Query().AnyAsync(semester => semester.SemesterId == model.SemesterId, cancellationToken))
        {
            errors.Add("SemesterId does not exist.");
        }

        if (!await subjects.Query().AnyAsync(subject => subject.SubjectId == model.SubjectId, cancellationToken))
        {
            errors.Add("SubjectId does not exist.");
        }

        if (errors.Count > 0)
        {
            throw new BadRequestException(errors);
        }
    }
}
