using Microsoft.EntityFrameworkCore;
using ServiceOrderManager.Application.Common.Interfaces.Persistence;
using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Infrastructure.Persistence;

/// <summary>
/// Contexto do Entity Framework Core. É o equivalente, no mundo .NET, ao
/// EntityManager/Session do JPA: representa a unidade de trabalho e o
/// "mapa" entre as entidades e as tabelas do banco.
/// </summary>
public class AppDbContext : DbContext, IUnitOfWork
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<ServiceOrder> ServiceOrders => Set<ServiceOrder>();
    public DbSet<ServiceOrderHistory> ServiceOrderHistories => Set<ServiceOrderHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // aplica todas as classes IEntityTypeConfiguration deste assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
