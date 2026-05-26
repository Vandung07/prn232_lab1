using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Interfaces;

public interface IStudentService
{
    Task<PagedResultModel<StudentModel>> GetStudentsAsync(ResourceQueryModel queryModel, CancellationToken cancellationToken = default);
    Task<StudentModel> GetStudentByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<StudentModel> CreateStudentAsync(StudentModel model, CancellationToken cancellationToken = default);
    Task<StudentModel> UpdateStudentAsync(int id, StudentModel model, CancellationToken cancellationToken = default);
    Task DeleteStudentAsync(int id, CancellationToken cancellationToken = default);
}
