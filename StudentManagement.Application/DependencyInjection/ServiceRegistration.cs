
using Microsoft.Extensions.DependencyInjection;
using Application.Students;
using Application.Subjects;
using Application.Enrollments;

namespace Application.DependencyInjection;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        // Register application services
        services.AddTransient<StudentService>();
        services.AddTransient<SubjectService>();
        services.AddTransient<EnrollmentService>();

        return services;
    }
}
