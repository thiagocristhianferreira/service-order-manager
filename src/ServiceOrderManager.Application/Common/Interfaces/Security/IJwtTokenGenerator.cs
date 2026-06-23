using ServiceOrderManager.Domain.Entities;

namespace ServiceOrderManager.Application.Common.Interfaces.Security;

/// <summary>
/// Gera o token JWT que o usuário usa para se autenticar nas demais rotas.
/// </summary>
public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
