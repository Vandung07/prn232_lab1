using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Interfaces;

public interface ISubjectService
{
    Task<PagedResultModel<SubjectModel>> GetSubjectsAsync(ResourceQueryModel queryModel, CancellationToken cancellationToken = default);
    Task<SubjectModel> GetSubjectByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<SubjectModel> CreateSubjectAsync(SubjectModel model, CancellationToken cancellationToken = default);
    Task<SubjectModel> UpdateSubjectAsync(int id, SubjectModel model, CancellationToken cancellationToken = default);
    Task DeleteSubjectAsync(int id, CancellationToken cancellationToken = default);
}
