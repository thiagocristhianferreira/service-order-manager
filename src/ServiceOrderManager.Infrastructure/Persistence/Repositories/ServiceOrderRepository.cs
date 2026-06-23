using Microsoft.EntityFrameworkCore;
using ServiceOrderManager.Application.Common.Interfaces.Persistence;
using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Infrastructure.Persistence.Repositories;

public class ServiceOrderRepository : IServiceOrderRepository
{
    private readonly AppDbContext _context;

    public ServiceOrderRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(ServiceOrder serviceOrder, CancellationToken cancellationToken = default)
        => await _context.ServiceOrders.AddAsync(serviceOrder, cancellationToken);

    public Task<ServiceOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.ServiceOrders
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public Task<ServiceOrder?> GetByIdWithHistoryAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.ServiceOrders
            .Include(o => o.Customer)
            .Include(o => o.History)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ServiceOrder>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.ServiceOrders
            .Include(o => o.Customer)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);
}
