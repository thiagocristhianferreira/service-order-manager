using ServiceOrderManager.Domain.Enums;
using ServiceOrderManager.Domain.Exceptions;

namespace ServiceOrderManager.Domain.Entities;

/// <summary>
/// Ordem de serviço (OS). Concentra as regras de negócio do ciclo de vida:
/// quais transições de status são permitidas e como o histórico é gerado.
/// </summary>
public class ServiceOrder
{
    private readonly List<ServiceOrderHistory> _history = new();

    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>Número sequencial e amigável da OS, usado para exibição.</summary>
    public int Number { get; private set; }

    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public ServiceOrderStatus Status { get; private set; } = ServiceOrderStatus.Aberta;

    public Guid CustomerId { get; private set; }
    public Customer? Customer { get; private set; }

    /// <summary>Usuário que abriu a OS.</summary>
    public Guid CreatedByUserId { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }

    public IReadOnlyCollection<ServiceOrderHistory> History => _history.AsReadOnly();

    private ServiceOrder() { }

    public ServiceOrder(string title, string description, Guid customerId, Guid createdByUserId)
    {
        Title = title;
        Description = description;
        CustomerId = customerId;
        CreatedByUserId = createdByUserId;
        Status = ServiceOrderStatus.Aberta;

        // toda OS nasce com um registro de histórico marcando a abertura
        _history.Add(new ServiceOrderHistory(Id, null, ServiceOrderStatus.Aberta, createdByUserId, "OS aberta"));
    }

    /// <summary>
    /// Muda o status da OS respeitando as transições válidas e registra
    /// a alteração no histórico. Lança <see cref="DomainException"/> quando
    /// a transição não é permitida.
    /// </summary>
    public void ChangeStatus(ServiceOrderStatus newStatus, Guid changedByUserId, string? comment)
    {
        if (newStatus == Status)
            throw new DomainException($"A OS já está no status '{Status}'.");

        if (!CanTransitionTo(newStatus))
            throw new DomainException($"Não é permitido mudar o status de '{Status}' para '{newStatus}'.");

        var oldStatus = Status;
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

        if (newStatus is ServiceOrderStatus.Concluida or ServiceOrderStatus.Cancelada)
            ClosedAt = DateTime.UtcNow;

        _history.Add(new ServiceOrderHistory(Id, oldStatus, newStatus, changedByUserId, comment));
    }

    /// <summary>
    /// Regras de transição:
    /// Aberta        -> EmAtendimento, Cancelada
    /// EmAtendimento -> Concluida, Cancelada
    /// Concluida     -> (final, não muda mais)
    /// Cancelada     -> (final, não muda mais)
    /// </summary>
    private bool CanTransitionTo(ServiceOrderStatus newStatus) => Status switch
    {
        ServiceOrderStatus.Aberta =>
            newStatus is ServiceOrderStatus.EmAtendimento or ServiceOrderStatus.Cancelada,
        ServiceOrderStatus.EmAtendimento =>
            newStatus is ServiceOrderStatus.Concluida or ServiceOrderStatus.Cancelada,
        _ => false
    };
}
