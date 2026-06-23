namespace ServiceOrderManager.Application.Common.Interfaces.Persistence;

/// <summary>
/// Agrupa as alterações pendentes e as persiste em uma única transação lógica.
/// Equivale, grosso modo, a dar "flush/commit" no contexto.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
