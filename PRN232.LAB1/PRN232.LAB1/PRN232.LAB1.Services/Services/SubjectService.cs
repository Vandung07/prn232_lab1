using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PRN232.LAB1.Repositories.Entities;
using PRN232.LAB1.Repositories.Interfaces;
using PRN232.LAB1.Services.Exceptions;
using PRN232.LAB1.Services.Helpers;
using PRN232.LAB1.Services.Interfaces;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Services;

public sealed class SubjectService(
    IRepository<Subject> subjects,
    IRepository<Course> courses,
    IUnitOfWork unitOfWork) : ISubjectService
{
    private static readonly IReadOnlyDictionary<string, Expression<Func<Subject, object>>> SortFields =
        new Dictionary<string, Expression<Func<Subject, object>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["subjectId"] = subject => subject.SubjectId,
            ["subjectCode"] = subject => subject.SubjectCode,
            ["subjectName"] = subject => subject.SubjectName,
            ["credit"] = subject => subject.Credit
        };

    public Task<PagedResultModel<SubjectModel>> GetSubjectsAsync(
        ResourceQueryModel queryModel,
        CancellationToken cancellationToken = default)
    {
        var includeCourses = queryModel.HasExpand("courses");
        var query = subjects.Query().AsNoTracking();

        if (includeCourses)
        {
            query = query.Include(subject => subject.Courses)
                .ThenInclude(course => course.Semester);
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Search))
        {
            var keyword = queryModel.Search.Trim();
            query = query.Where(subject =>
                subject.SubjectCode.Contains(keyword) ||
                subject.SubjectName.Contains(keyword));
        }

        query = query.ApplySorting(queryModel.Sort, SortFields, "subjectId");
        return query.ToPagedResultAsync(queryModel, subject => ModelMapper.ToSubjectModel(subject, includeCourses), cancellationToken);
    }

    public async Task<SubjectModel> GetSubjectByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var subject = await subjects.Query()
            .AsNoTracking()
            .Include(item => item.Courses)
            .ThenInclude(course => course.Semester)
            .FirstOrDefaultAsync(item => item.SubjectId == id, cancellationToken);

        return subject is null
            ? throw new NotFoundException($"Subject with id {id} was not found.")
            : ModelMapper.ToSubjectModel(subject, includeCourses: true);
    }

    public async Task<SubjectModel> CreateSubjectAsync(SubjectModel model, CancellationToken cancellationToken = default)
    {
        ValidateSubject(model);

        var subjectCode = model.SubjectCode.Trim();
        var exists = await subjects.Query().AnyAsync(subject => subject.SubjectCode == subjectCode, cancellationToken);
        if (exists)
        {
            throw new BadRequestException("SubjectCode already exists.");
        }

        var entity = new Subject
        {
            SubjectCode = subjectCode,
            SubjectName = model.SubjectName.Trim(),
            Credit = model.Credit
        };

        await subjects.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ModelMapper.ToSubjectModel(entity);
    }

    public async Task<SubjectModel> UpdateSubjectAsync(int id, SubjectModel model, CancellationToken cancellationToken = default)
    {
        ValidateSubject(model);

        var entity = await subjects.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Subject with id {id} was not found.");

        var subjectCode = model.SubjectCode.Trim();
        var exists = await subjects.Query().AnyAsync(
            subject => subject.SubjectId != id && subject.SubjectCode == subjectCode,
            cancellationToken);
        if (exists)
        {
            throw new BadRequestException("SubjectCode already exists.");
        }

        entity.SubjectCode = subjectCode;
        entity.SubjectName = model.SubjectName.Trim();
        entity.Credit = model.Credit;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ModelMapper.ToSubjectModel(entity);
    }

    public async Task DeleteSubjectAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await subjects.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Subject with id {id} was not found.");

        var hasCourses = await courses.Query().AnyAsync(course => course.SubjectId == id, cancellationToken);
        if (hasCourses)
        {
            throw new BadRequestException("Subject cannot be deleted because it has courses.");
        }

        subjects.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateSubject(SubjectModel model)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(model.SubjectCode))
        {
            errors.Add("SubjectCode is required.");
        }

        if (string.IsNullOrWhiteSpace(model.SubjectName))
        {
            errors.Add("SubjectName is required.");
        }

        if (model.Credit <= 0)
        {
            errors.Add("Credit must be greater than 0.");
        }

        if (errors.Count > 0)
        {
            throw new BadRequestException(errors);
        }
    }
}
