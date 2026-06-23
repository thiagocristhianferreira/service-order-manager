using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceOrderManager.Application.Common.Interfaces.Persistence;
using ServiceOrderManager.Infrastructure.Persistence;
using ServiceOrderManager.Infrastructure.Persistence.Repositories;

namespace ServiceOrderManager.Infrastructure;

/// <summary>
/// Concentra o registro dos serviços da camada de infraestrutura no
/// contêiner de DI (banco, repositórios e, mais à frente, segurança).
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // o AppDbContext é a nossa unidade de trabalho
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IServiceOrderRepository, ServiceOrderRepository>();

        return services;
    }
}
