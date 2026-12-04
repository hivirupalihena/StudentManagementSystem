using Application.Interfaces;
using Application.Students;
using Application.Subjects;
using Application.Enrollments;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleApp.DependencyInjection;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        // Register repositories
        services.AddSingleton<IStudentRepository, StudentRepository>();
        services.AddSingleton<ISubjectRepository, SubjectRepository>();
        services.AddSingleton<IStudentSubjectRepository, StudentSubjectRepository>();

        // Register application services
        services.AddTransient<StudentService>();
        services.AddTransient<SubjectService>();
        services.AddTransient<EnrollmentService>();

        return services;
    }
}