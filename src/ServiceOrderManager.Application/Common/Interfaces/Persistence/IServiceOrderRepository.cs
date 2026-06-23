using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Application.Common.Interfaces.Persistence;

public interface IServiceOrderRepository
{
    Task AddAsync(ServiceOrder serviceOrder, CancellationToken cancellationToken = default);

    /// <summary>Carrega a OS já com o cliente associado.</summary>
    Task<ServiceOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Carrega a OS incluindo a coleção de histórico.</summary>
    Task<ServiceOrder?> GetByIdWithHistoryAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ServiceOrder>> GetAllAsync(CancellationToken cancellationToken = default);
}
