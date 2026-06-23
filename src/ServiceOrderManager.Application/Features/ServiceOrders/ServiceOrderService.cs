using FluentValidation;
using ServiceOrderManager.Application.Common.Exceptions;
using ServiceOrderManager.Application.Common.Interfaces.Persistence;
using ServiceOrderManager.Application.Common.Interfaces.Security;
using ServiceOrderManager.Application.Features.ServiceOrders.Dtos;
using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Application.Features.ServiceOrders;

public class ServiceOrderService : IServiceOrderService
{
    private readonly IServiceOrderRepository _serviceOrders;
    private readonly ICustomerRepository _customers;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IValidator<CreateServiceOrderRequest> _createValidator;
    private readonly IValidator<UpdateStatusRequest> _statusValidator;

    public ServiceOrderService(
        IServiceOrderRepository serviceOrders,
        ICustomerRepository customers,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IValidator<CreateServiceOrderRequest> createValidator,
        IValidator<UpdateStatusRequest> statusValidator)
    {
        _serviceOrders = serviceOrders;
        _customers = customers;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _statusValidator = statusValidator;
    }

    public async Task<ServiceOrderResponse> CreateAsync(CreateServiceOrderRequest request, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        // o cliente precisa existir antes de abrir uma OS pra ele
        var customer = await _customers.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw NotFoundException.For("Cliente", request.CustomerId);

        var order = new ServiceOrder(
            request.Title.Trim(),
            request.Description.Trim(),
            customer.Id,
            _currentUser.Id);

        await _serviceOrders.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // recarrega já com o cliente pra montar a resposta completa
        var created = await _serviceOrders.GetByIdAsync(order.Id, cancellationToken);
        return created!.ToResponse();
    }

    public async Task<IReadOnlyList<ServiceOrderResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _serviceOrders.GetAllAsync(cancellationToken);
        return orders.Select(o => o.ToResponse()).ToList();
    }

    public async Task<ServiceOrderResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _serviceOrders.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For("Ordem de serviço", id);

        return order.ToResponse();
    }

    public async Task<ServiceOrderResponse> ChangeStatusAsync(Guid id, UpdateStatusRequest request, CancellationToken cancellationToken = default)
    {
        await _statusValidator.ValidateAndThrowAsync(request, cancellationToken);

        var order = await _serviceOrders.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For("Ordem de serviço", id);

        // a regra de transição válida mora dentro do domínio (ServiceOrder)
        order.ChangeStatus(request.Status, _currentUser.Id, request.Comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return order.ToResponse();
    }

    public async Task<IReadOnlyList<ServiceOrderHistoryResponse>> GetHistoryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _serviceOrders.GetByIdWithHistoryAsync(id, cancellationToken)
            ?? throw NotFoundException.For("Ordem de serviço", id);

        return order.History
            .OrderBy(h => h.ChangedAt)
            .Select(h => h.ToResponse())
            .ToList();
    }
}
