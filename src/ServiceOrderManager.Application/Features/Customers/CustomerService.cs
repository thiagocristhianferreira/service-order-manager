using FluentValidation;
using ServiceOrderManager.Application.Common.Exceptions;
using ServiceOrderManager.Application.Common.Interfaces.Persistence;
using ServiceOrderManager.Application.Features.Customers.Dtos;
using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Application.Features.Customers;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customers;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateCustomerRequest> _createValidator;
    private readonly IValidator<UpdateCustomerRequest> _updateValidator;

    public CustomerService(
        ICustomerRepository customers,
        IUnitOfWork unitOfWork,
        IValidator<CreateCustomerRequest> createValidator,
        IValidator<UpdateCustomerRequest> updateValidator)
    {
        _customers = customers;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        if (await _customers.DocumentExistsAsync(request.Document, null, cancellationToken))
            throw new ConflictException("Já existe um cliente com esse documento.");

        var customer = new Customer(request.Name.Trim(), request.Email.Trim(), request.Phone.Trim(), request.Document.Trim());

        await _customers.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.ToResponse();
    }

    public async Task<IReadOnlyList<CustomerResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var customers = await _customers.GetAllAsync(cancellationToken);
        return customers.Select(c => c.ToResponse()).ToList();
    }

    public async Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _customers.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For("Cliente", id);

        return customer.ToResponse();
    }

    public async Task<CustomerResponse> UpdateAsync(Guid id, UpdateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var customer = await _customers.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For("Cliente", id);

        // o documento continua único, mas ignorando o próprio cliente sendo editado
        if (await _customers.DocumentExistsAsync(request.Document, id, cancellationToken))
            throw new ConflictException("Já existe outro cliente com esse documento.");

        customer.Update(request.Name.Trim(), request.Email.Trim(), request.Phone.Trim(), request.Document.Trim());
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.ToResponse();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _customers.GetByIdAsync(id, cancellationToken)
            ?? throw NotFoundException.For("Cliente", id);

        _customers.Remove(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
