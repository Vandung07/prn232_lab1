using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PRN232.LAB1.Repositories.Entities;
using PRN232.LAB1.Repositories.Interfaces;
using PRN232.LAB1.Services.Exceptions;
using PRN232.LAB1.Services.Helpers;
using PRN232.LAB1.Services.Interfaces;
using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Services;

public sealed class SemesterService(
    IRepository<Semester> semesters,
    IRepository<Course> courses,
    IUnitOfWork unitOfWork) : ISemesterService
{
    private static readonly IReadOnlyDictionary<string, Expression<Func<Semester, object>>> SortFields =
        new Dictionary<string, Expression<Func<Semester, object>>>(StringComparer.OrdinalIgnoreCase)
        {
            ["semesterId"] = semester => semester.SemesterId,
            ["semesterName"] = semester => semester.SemesterName,
            ["startDate"] = semester => semester.StartDate,
            ["endDate"] = semester => semester.EndDate
        };

    public Task<PagedResultModel<SemesterModel>> GetSemestersAsync(
        ResourceQueryModel queryModel,
        CancellationToken cancellationToken = default)
    {
        var includeCourses = queryModel.HasExpand("courses");
        var query = semesters.Query().AsNoTracking();

        if (includeCourses)
        {
            query = query.Include(semester => semester.Courses)
                .ThenInclude(course => course.Subject);
        }

        if (!string.IsNullOrWhiteSpace(queryModel.Search))
        {
            var keyword = queryModel.Search.Trim();
            query = query.Where(semester => semester.SemesterName.Contains(keyword));
        }

        query = query.ApplySorting(queryModel.Sort, SortFields, "semesterId");
        return query.ToPagedResultAsync(queryModel, semester => ModelMapper.ToSemesterModel(semester, includeCourses), cancellationToken);
    }

    public async Task<SemesterModel> GetSemesterByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var semester = await semesters.Query()
            .AsNoTracking()
            .Include(item => item.Courses)
            .ThenInclude(course => course.Subject)
            .FirstOrDefaultAsync(item => item.SemesterId == id, cancellationToken);

        return semester is null
            ? throw new NotFoundException($"Semester with id {id} was not found.")
            : ModelMapper.ToSemesterModel(semester, includeCourses: true);
    }

    public async Task<SemesterModel> CreateSemesterAsync(SemesterModel model, CancellationToken cancellationToken = default)
    {
        ValidateSemester(model);

        var entity = new Semester
        {
            SemesterName = model.SemesterName.Trim(),
            StartDate = model.StartDate,
            EndDate = model.EndDate
        };

        await semesters.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ModelMapper.ToSemesterModel(entity);
    }

    public async Task<SemesterModel> UpdateSemesterAsync(int id, SemesterModel model, CancellationToken cancellationToken = default)
    {
        ValidateSemester(model);

        var entity = await semesters.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Semester with id {id} was not found.");

        entity.SemesterName = model.SemesterName.Trim();
        entity.StartDate = model.StartDate;
        entity.EndDate = model.EndDate;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ModelMapper.ToSemesterModel(entity);
    }

    public async Task DeleteSemesterAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await semesters.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Semester with id {id} was not found.");

        var hasCourses = await courses.Query().AnyAsync(course => course.SemesterId == id, cancellationToken);
        if (hasCourses)
        {
            throw new BadRequestException("Semester cannot be deleted because it has courses.");
        }

        semesters.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateSemester(SemesterModel model)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(model.SemesterName))
        {
            errors.Add("SemesterName is required.");
        }

        if (model.EndDate <= model.StartDate)
        {
            errors.Add("EndDate must be later than StartDate.");
        }

        if (errors.Count > 0)
        {
            throw new BadRequestException(errors);
        }
    }
}
