namespace ServiceOrderManager.Application.Common.Exceptions;

/// <summary>
/// Lançada quando um recurso pedido não existe. Vira 404 na API.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public static NotFoundException For(string resource, Guid id)
        => new($"{resource} com id '{id}' não foi encontrado(a).");
}
