using ServiceOrderManager.Application.Features.Customers.Dtos;
using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Application.Features.Customers;

/// <summary>
/// Conversão simples de entidade -> DTO de resposta. Sem AutoMapper de
/// propósito, pra deixar explícito o que sai pra fora da API.
/// </summary>
public static class CustomerMapping
{
    public static CustomerResponse ToResponse(this Customer customer) => new(
        customer.Id,
        customer.Name,
        customer.Email,
        customer.Phone,
        customer.Document,
        customer.CreatedAt,
        customer.UpdatedAt);
}
