namespace ServiceOrderManager.Application.Common.Interfaces.Security;

/// <summary>
/// Expõe o usuário autenticado na requisição atual. A implementação
/// lê as claims do JWT a partir do HttpContext (fica na camada da API).
/// </summary>
public interface ICurrentUser
{
    Guid Id { get; }
}
