using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Application.Common.Interfaces.Persistence;

public interface ICustomerRepository
{
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> DocumentExistsAsync(string document, Guid? ignoreId = null, CancellationToken cancellationToken = default);
    void Remove(Customer customer);
}
