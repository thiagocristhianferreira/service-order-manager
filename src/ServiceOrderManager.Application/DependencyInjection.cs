using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ServiceOrderManager.Application.Features.Auth;
using ServiceOrderManager.Application.Features.Customers;
using ServiceOrderManager.Application.Features.ServiceOrders;

namespace ServiceOrderManager.Application;

/// <summary>
/// Registra os serviços de caso de uso e os validadores da camada Application.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // pega todos os AbstractValidator deste assembly de uma vez
        services.AddValidatorsFromAssemblyContaining<IAuthService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IServiceOrderService, ServiceOrderService>();

        return services;
    }
}
