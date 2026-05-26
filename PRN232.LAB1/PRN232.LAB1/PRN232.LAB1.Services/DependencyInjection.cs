using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PRN232.LAB1.Repositories;
using PRN232.LAB1.Repositories.Data;
using PRN232.LAB1.Services.Interfaces;
using PRN232.LAB1.Services.Services;

namespace PRN232.LAB1.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddLmsServices(this IServiceCollection services, string connectionString)
    {
        services.AddRepositories(connectionString);
        services.AddScoped<ISemesterService, SemesterService>();
        services.AddScoped<ISubjectService, SubjectService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IEnrollmentService, EnrollmentService>();

        return services;
    }

    public static async Task ApplyLmsMigrationsAsync(
        this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        const int maxAttempts = 10;
        var delay = TimeSpan.FromSeconds(5);

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
                await dbContext.Database.MigrateAsync(cancellationToken);
                return;
            }
            catch when (attempt < maxAttempts)
            {
                await Task.Delay(delay, cancellationToken);
            }
        }
    }
}
