namespace ServiceOrderManager.Application.Common.Exceptions;

/// <summary>
/// Lançada quando a operação conflita com o estado atual (ex.: e-mail ou
/// documento já cadastrado). Vira 409 na API.
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
