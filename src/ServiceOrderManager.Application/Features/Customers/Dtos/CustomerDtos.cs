namespace ServiceOrderManager.Application.Features.Customers.Dtos;

public record CreateCustomerRequest(string Name, string Email, string Phone, string Document);

public record UpdateCustomerRequest(string Name, string Email, string Phone, string Document);

public record CustomerResponse(
    Guid Id,
    string Name,
    string Email,
    string Phone,
    string Document,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
