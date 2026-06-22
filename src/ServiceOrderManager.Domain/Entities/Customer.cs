namespace ServiceOrderManager.Domain.Entities;

/// <summary>
/// Cliente para o qual as ordens de serviço são abertas.
/// </summary>
public class Customer
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;

    /// <summary>CPF ou CNPJ do cliente.</summary>
    public string Document { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }

    private Customer() { }

    public Customer(string name, string email, string phone, string document)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Document = document;
    }

    public void Update(string name, string email, string phone, string document)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Document = document;
        UpdatedAt = DateTime.UtcNow;
    }
}
