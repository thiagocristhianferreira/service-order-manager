using ServiceOrderManager.Domain.Enums;

namespace ServiceOrderManager.Application.Features.ServiceOrders.Dtos;

public record CreateServiceOrderRequest(string Title, string Description, Guid CustomerId);

public record UpdateStatusRequest(ServiceOrderStatus Status, string? Comment);

public record ServiceOrderCustomerDto(Guid Id, string Name);

public record ServiceOrderResponse(
    Guid Id,
    int Number,
    string Title,
    string Description,
    ServiceOrderStatus Status,
    ServiceOrderCustomerDto Customer,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? ClosedAt);

public record ServiceOrderHistoryResponse(
    Guid Id,
    ServiceOrderStatus? OldStatus,
    ServiceOrderStatus NewStatus,
    string? Comment,
    Guid ChangedByUserId,
    DateTime ChangedAt);
