namespace ServiceOrderManager.Application.Common.Interfaces.Security;

/// <summary>
/// Abstrai o algoritmo de hash de senha. A implementação concreta
/// (BCrypt) fica na camada de infraestrutura.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
