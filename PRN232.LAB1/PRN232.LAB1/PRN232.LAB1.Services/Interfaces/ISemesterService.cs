using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Interfaces;

public interface ISemesterService
{
    Task<PagedResultModel<SemesterModel>> GetSemestersAsync(ResourceQueryModel queryModel, CancellationToken cancellationToken = default);
    Task<SemesterModel> GetSemesterByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<SemesterModel> CreateSemesterAsync(SemesterModel model, CancellationToken cancellationToken = default);
    Task<SemesterModel> UpdateSemesterAsync(int id, SemesterModel model, CancellationToken cancellationToken = default);
    Task DeleteSemesterAsync(int id, CancellationToken cancellationToken = default);
}
