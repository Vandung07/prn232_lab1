using PRN232.LAB1.Services.Models;

namespace PRN232.LAB1.Services.Interfaces;

public interface ICourseService
{
    Task<PagedResultModel<CourseModel>> GetCoursesAsync(ResourceQueryModel queryModel, CancellationToken cancellationToken = default);
    Task<CourseModel> GetCourseByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CourseModel> CreateCourseAsync(CourseModel model, CancellationToken cancellationToken = default);
    Task<CourseModel> UpdateCourseAsync(int id, CourseModel model, CancellationToken cancellationToken = default);
    Task DeleteCourseAsync(int id, CancellationToken cancellationToken = default);
}
