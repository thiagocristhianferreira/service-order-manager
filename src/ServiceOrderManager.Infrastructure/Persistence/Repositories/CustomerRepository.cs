using Microsoft.EntityFrameworkCore;
using ServiceOrderManager.Application.Common.Interfaces.Persistence;
using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Infrastructure.Persistence.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
        => await _context.Customers.AddAsync(customer, cancellationToken);

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

    public Task<bool> DocumentExistsAsync(string document, Guid? ignoreId = null, CancellationToken cancellationToken = default)
        => _context.Customers.AnyAsync(
            c => c.Document == document && (ignoreId == null || c.Id != ignoreId),
            cancellationToken);

    public void Remove(Customer customer) => _context.Customers.Remove(customer);
}
