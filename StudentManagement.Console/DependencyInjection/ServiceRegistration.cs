using Application.Interfaces;
using Application.Students;
using Application.Subjects;
using Application.Enrollments;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentManagement.Infrastructure.Data;
using StudentManagement.Infrastructure.Repositories;

namespace ConsoleApp.DependencyInjection;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        // Register DbContext
        services.AddDbContext<StudentDbContext>(options =>
            options.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=StudentManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
            ));

        // Register repositories
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<ISubjectRepository, SubjectRepository>();
        services.AddScoped<IStudentSubjectRepository, StudentSubjectRepository>();

        // Register application services
        services.AddTransient<StudentService>();
        services.AddTransient<SubjectService>();
        services.AddTransient<EnrollmentService>();

        return services;
    }
}