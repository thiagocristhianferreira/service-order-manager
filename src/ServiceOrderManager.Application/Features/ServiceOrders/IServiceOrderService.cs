using ServiceOrderManager.Application.Features.ServiceOrders.Dtos;

namespace ServiceOrderManager.Application.Features.ServiceOrders;

public interface IServiceOrderService
{
    Task<ServiceOrderResponse> CreateAsync(CreateServiceOrderRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceOrderResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ServiceOrderResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceOrderResponse> ChangeStatusAsync(Guid id, UpdateStatusRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceOrderHistoryResponse>> GetHistoryAsync(Guid id, CancellationToken cancellationToken = default);
}
