using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceOrderManager.Application.Common.Interfaces.Persistence;
using ServiceOrderManager.Application.Common.Interfaces.Security;
using ServiceOrderManager.Infrastructure.Persistence;
using ServiceOrderManager.Infrastructure.Persistence.Repositories;
using ServiceOrderManager.Infrastructure.Security;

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
            options.UseNpgsql(connectionString, npgsql =>
                // o banco pode demorar a ficar pronto (ex.: subindo via docker),
                // então deixo o EF tentar reconectar algumas vezes antes de falhar
                npgsql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(5), errorCodesToAdd: null)));

        // o AppDbContext é a nossa unidade de trabalho
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IServiceOrderRepository, ServiceOrderRepository>();

        // segurança: hash de senha e geração de token
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
