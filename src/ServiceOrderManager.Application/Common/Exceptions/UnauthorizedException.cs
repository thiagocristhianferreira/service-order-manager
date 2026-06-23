namespace ServiceOrderManager.Application.Common.Exceptions;

/// <summary>
/// Lançada em falha de autenticação (credenciais inválidas). Vira 401 na API.
/// </summary>
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}
