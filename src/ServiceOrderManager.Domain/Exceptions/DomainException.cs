namespace ServiceOrderManager.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando uma regra de negócio do domínio é violada
/// (ex.: tentar concluir uma OS já cancelada). É tratada na API e
/// devolvida como 400 / 409 para o cliente.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
