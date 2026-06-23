using ServiceOrderManager.Application.Common.Interfaces.Security;

namespace ServiceOrderManager.Infrastructure.Security;

/// <summary>
/// Implementação de hash de senha usando BCrypt. O BCrypt já cuida do
/// salt internamente, por isso não guardamos salt separado.
/// </summary>
public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string passwordHash)
        => BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
