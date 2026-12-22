using Microsoft.Extensions.DependencyInjection;
using Application.DependencyInjection;
using StudentManagement.Infrastructure.DependencyInjection;

namespace ConsoleApp.DependencyInjection;

public static class ServiceRegistration
{
    public static IServiceCollection AddConsoleServices(
        this IServiceCollection services)
    {
        services.AddApplicationServices();
        services.AddInfrastructureServices();

        return services;
    }
}
