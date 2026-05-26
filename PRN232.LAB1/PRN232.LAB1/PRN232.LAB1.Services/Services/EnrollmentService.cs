using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PRN232.LAB1.Repositories.Entities;
using PRN232.LAB1.Repositories.Interfaces;
using PRN232.LAB1.Services.Exceptions;
using PRN232.LAB1.Services.Helpers;
using PRN232.LAB1.Services.Interfaces;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Services;

public sealed class EnrollmentService(
    IRepository<Enrollment> enrollments,
    IRepository<Student> students,
    IRepository<Course> courses,
    IUnitOfWork unitOfWork) : IEnrollmentService
{
    private static readonly IReadOnlyDictionary<string, Expression<Func<Enrollment, object>>> SortFields =
        new Dictionary<string, Expression<Func<Enrollment, object>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["enrollmentId"] = enrollment => enrollment.EnrollmentId,
            ["studentId"] = enrollment => enrollment.StudentId,
            ["courseId"] = enrollment => enrollment.CourseId,
            ["enrollDate"] = enrollment => enrollment.EnrollDate,
            ["status"] = enrollment => enrollment.Status,
            ["studentName"] = enrollment => enrollment.Student!.FullName,
            ["courseName"] = enrollment => enrollment.Course!.CourseName
        };

    public Task<PagedResultModel<EnrollmentModel>> GetEnrollmentsAsync(
        ResourceQueryModel queryModel,
        CancellationToken cancellationToken = default)
    {
        var includeStudent = queryModel.HasExpand("student");
        var includeCourse = queryModel.HasExpand("course");
        var query = enrollments.Query().AsNoTracking();

        if (includeStudent)
        {
            query = query.Include(enrollment => enrollment.Student);
        }

        if (includeCourse)
        {
            query = query.Include(enrollment => enrollment.Course)
                .ThenInclude(course => course!.Semester)
                .Include(enrollment => enrollment.Course)
                .ThenInclude(course => course!.Subject);
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Search))
        {
            var keyword = queryModel.Search.Trim();
            query = query.Where(enrollment =>
                enrollment.Status.Contains(keyword) ||
                enrollment.Student!.FullName.Contains(keyword) ||
                enrollment.Student.Email.Contains(keyword) ||
                enrollment.Course!.CourseName.Contains(keyword));
        }

        query = query.ApplySorting(queryModel.Sort, SortFields, "enrollmentId");
        return query.ToPagedResultAsync(
            queryModel,
            enrollment => ModelMapper.ToEnrollmentModel(enrollment, includeStudent, includeCourse, includeCourseDetails: includeCourse),
            cancellationToken);
    }

    public async Task<PagedResultModel<EnrollmentModel>> GetEnrollmentsByCourseAsync(
        int courseId,
        ResourceQueryModel queryModel,
        CancellationToken cancellationToken = default)
    {
        if (!await courses.Query().AnyAsync(course => course.CourseId == courseId, cancellationToken))
        {
            throw new NotFoundException($"Course with id {courseId} was not found.");
        }

        var includeStudent = queryModel.HasExpand("student");
        var includeCourse = queryModel.HasExpand("course");
        var query = enrollments.Query().AsNoTracking().Where(enrollment => enrollment.CourseId == courseId);

        if (includeStudent)
        {
            query = query.Include(enrollment => enrollment.Student);
        }

        if (includeCourse)
        {
            query = query.Include(enrollment => enrollment.Course)
                .ThenInclude(course => course!.Semester)
                .Include(enrollment => enrollment.Course)
                .ThenInclude(course => course!.Subject);
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Search))
        {
            var keyword = queryModel.Search.Trim();
            query = query.Where(enrollment =>
                enrollment.Status.Contains(keyword) ||
                enrollment.Student!.FullName.Contains(keyword) ||
                enrollment.Student.Email.Contains(keyword));
        }

        query = query.ApplySorting(queryModel.Sort, SortFields, "enrollmentId");
        return await query.ToPagedResultAsync(
            queryModel,
            enrollment => ModelMapper.ToEnrollmentModel(enrollment, includeStudent, includeCourse, includeCourseDetails: includeCourse),
            cancellationToken);
    }

    public async Task<EnrollmentModel> GetEnrollmentByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var enrollment = await enrollments.Query()
            .AsNoTracking()
            .Include(item => item.Student)
            .Include(item => item.Course)
            .ThenInclude(course => course!.Semester)
            .Include(item => item.Course)
            .ThenInclude(course => course!.Subject)
            .FirstOrDefaultAsync(item => item.EnrollmentId == id, cancellationToken);

        return enrollment is null
            ? throw new NotFoundException($"Enrollment with id {id} was not found.")
            : ModelMapper.ToEnrollmentModel(enrollment, includeStudent: true, includeCourse: true, includeCourseDetails: true);
    }

    public async Task<EnrollmentModel> CreateEnrollmentAsync(EnrollmentModel model, CancellationToken cancellationToken = default)
    {
        await ValidateEnrollmentAsync(model, cancellationToken);

        var entity = new Enrollment
        {
            StudentId = model.StudentId,
            CourseId = model.CourseId,
            EnrollDate = model.EnrollDate == default ? DateTime.UtcNow : model.EnrollDate,
            Status = model.Status.Trim()
        };

        await enrollments.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetEnrollmentByIdAsync(entity.EnrollmentId, cancellationToken);
    }

    public async Task<EnrollmentModel> UpdateEnrollmentAsync(int id, EnrollmentModel model, CancellationToken cancellationToken = default)
    {
        await ValidateEnrollmentAsync(model, cancellationToken);

        var entity = await enrollments.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Enrollment with id {id} was not found.");

        entity.StudentId = model.StudentId;
        entity.CourseId = model.CourseId;
        entity.EnrollDate = model.EnrollDate == default ? entity.EnrollDate : model.EnrollDate;
        entity.Status = model.Status.Trim();

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetEnrollmentByIdAsync(id, cancellationToken);
    }

    public async Task DeleteEnrollmentAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await enrollments.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Enrollment with id {id} was not found.");

        enrollments.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidateEnrollmentAsync(EnrollmentModel model, CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        if (!await students.Query().AnyAsync(student => student.StudentId == model.StudentId, cancellationToken))
        {
            errors.Add("StudentId does not exist.");
        }

        if (!await courses.Query().AnyAsync(course => course.CourseId == model.CourseId, cancellationToken))
        {
            errors.Add("CourseId does not exist.");
        }

        if (string.IsNullOrWhiteSpace(model.Status))
        {
            errors.Add("Status is required.");
        }

        if (errors.Count > 0)
        {
            throw new BadRequestException(errors);
        }
    }
}
