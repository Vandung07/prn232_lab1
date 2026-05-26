using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Interfaces;

public interface IEnrollmentService
{
    Task<PagedResultModel<EnrollmentModel>> GetEnrollmentsAsync(ResourceQueryModel queryModel, CancellationToken cancellationToken = default);
    Task<PagedResultModel<EnrollmentModel>> GetEnrollmentsByCourseAsync(int courseId, ResourceQueryModel queryModel, CancellationToken cancellationToken = default);
    Task<EnrollmentModel> GetEnrollmentByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<EnrollmentModel> CreateEnrollmentAsync(EnrollmentModel model, CancellationToken cancellationToken = default);
    Task<EnrollmentModel> UpdateEnrollmentAsync(int id, EnrollmentModel model, CancellationToken cancellationToken = default);
    Task DeleteEnrollmentAsync(int id, CancellationToken cancellationToken = default);
}
