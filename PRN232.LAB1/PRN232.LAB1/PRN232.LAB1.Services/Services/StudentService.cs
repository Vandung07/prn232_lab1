using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PRN232.LAB1.Repositories.Entities;
using PRN232.LAB1.Repositories.Interfaces;
using PRN232.LAB1.Services.Exceptions;
using PRN232.LAB1.Services.Helpers;
using PRN232.LAB1.Services.Interfaces;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Services;

public sealed class StudentService(
    IRepository<Student> students,
    IUnitOfWork unitOfWork) : IStudentService
{
    private static readonly IReadOnlyDictionary<string, Expression<Func<Student, object>>> SortFields =
        new Dictionary<string, Expression<Func<Student, object>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["studentId"] = student => student.StudentId,
            ["fullName"] = student => student.FullName,
            ["email"] = student => student.Email,
            ["dateOfBirth"] = student => student.DateOfBirth
        };

    public Task<PagedResultModel<StudentModel>> GetStudentsAsync(
        ResourceQueryModel queryModel,
        CancellationToken cancellationToken = default)
    {
        var includeEnrollments = queryModel.HasExpand("enrollments") ||
                                 queryModel.HasExpand("course") ||
                                 queryModel.HasExpand("courses");
        var includeCourses = queryModel.HasExpand("course") || queryModel.HasExpand("courses");
        var query = students.Query().AsNoTracking();

        if (includeEnrollments && includeCourses)
        {
            query = query.Include(student => student.Enrollments)
                .ThenInclude(enrollment => enrollment.Course)
                .ThenInclude(course => course!.Semester)
                .Include(student => student.Enrollments)
                .ThenInclude(enrollment => enrollment.Course)
                .ThenInclude(course => course!.Subject);
        }
        else if (includeEnrollments)
        {
            query = query.Include(student => student.Enrollments);
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Search))
        {
            var keyword = queryModel.Search.Trim();
            query = query.Where(student =>
                student.FullName.Contains(keyword) ||
                student.Email.Contains(keyword));
        }

        query = query.ApplySorting(queryModel.Sort, SortFields, "studentId");
        return query.ToPagedResultAsync(
            queryModel,
            student => ModelMapper.ToStudentModel(student, includeEnrollments, includeCourses),
            cancellationToken);
    }

    public async Task<StudentModel> GetStudentByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await students.Query()
            .AsNoTracking()
            .Include(item => item.Enrollments)
            .ThenInclude(enrollment => enrollment.Course)
            .ThenInclude(course => course!.Semester)
            .Include(item => item.Enrollments)
            .ThenInclude(enrollment => enrollment.Course)
            .ThenInclude(course => course!.Subject)
            .FirstOrDefaultAsync(item => item.StudentId == id, cancellationToken);

        return student is null
            ? throw new NotFoundException($"Student with id {id} was not found.")
            : ModelMapper.ToStudentModel(student, includeEnrollments: true, includeEnrollmentCourses: true);
    }

    public async Task<StudentModel> CreateStudentAsync(StudentModel model, CancellationToken cancellationToken = default)
    {
        await ValidateStudentAsync(model, cancellationToken);

        var entity = new Student
        {
            FullName = model.FullName.Trim(),
            Email = model.Email.Trim(),
            DateOfBirth = model.DateOfBirth
        };

        await students.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ModelMapper.ToStudentModel(entity);
    }

    public async Task<StudentModel> UpdateStudentAsync(int id, StudentModel model, CancellationToken cancellationToken = default)
    {
        await ValidateStudentAsync(model, cancellationToken, id);

        var entity = await students.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Student with id {id} was not found.");

        entity.FullName = model.FullName.Trim();
        entity.Email = model.Email.Trim();
        entity.DateOfBirth = model.DateOfBirth;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ModelMapper.ToStudentModel(entity);
    }

    public async Task DeleteStudentAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await students.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Student with id {id} was not found.");

        students.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidateStudentAsync(
        StudentModel model,
        CancellationToken cancellationToken,
        int? currentStudentId = null)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(model.FullName))
        {
            errors.Add("FullName is required.");
        }

        if (string.IsNullOrWhiteSpace(model.Email))
        {
            errors.Add("Email is required.");
        }

        if (model.DateOfBirth == default)
        {
            errors.Add("DateOfBirth is required.");
        }

        var email = model.Email.Trim();
        var emailExists = await students.Query().AnyAsync(
            student => student.Email == email && (!currentStudentId.HasValue || student.StudentId != currentStudentId.Value),
            cancellationToken);
        if (emailExists)
        {
            errors.Add("Email already exists.");
        }

        if (errors.Count > 0)
        {
            throw new BadRequestException(errors);
        }
    }
}
