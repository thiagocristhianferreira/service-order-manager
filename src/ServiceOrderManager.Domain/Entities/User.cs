namespace ServiceOrderManager.Domain.Entities;

/// <summary>
/// Usuário do sistema. É quem faz login e abre/atende as ordens de serviço.
/// A senha nunca é guardada em texto puro, apenas o hash.
/// </summary>
public class User
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    // EF Core precisa de um construtor sem parâmetros para materializar a entidade.
    private User() { }

    public User(string name, string email, string passwordHash)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
    }

    public void ChangePasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }
}
