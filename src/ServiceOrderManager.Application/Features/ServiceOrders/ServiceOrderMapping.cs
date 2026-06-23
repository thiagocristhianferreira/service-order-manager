using ServiceOrderManager.Application.Features.ServiceOrders.Dtos;
using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Application.Features.ServiceOrders;

public static class ServiceOrderMapping
{
    public static ServiceOrderResponse ToResponse(this ServiceOrder order) => new(
        order.Id,
        order.Number,
        order.Title,
        order.Description,
        order.Status,
        new ServiceOrderCustomerDto(
            order.CustomerId,
            order.Customer?.Name ?? string.Empty),
        order.CreatedAt,
        order.UpdatedAt,
        order.ClosedAt);

    public static ServiceOrderHistoryResponse ToResponse(this ServiceOrderHistory history) => new(
        history.Id,
        history.OldStatus,
        history.NewStatus,
        history.Comment,
        history.ChangedByUserId,
        history.ChangedAt);
}
