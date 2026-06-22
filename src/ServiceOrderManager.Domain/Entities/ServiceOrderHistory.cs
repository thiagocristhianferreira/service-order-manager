using ServiceOrderManager.Domain.Enums;

namespace ServiceOrderManager.Domain.Entities;

/// <summary>
/// Registro imutável de cada mudança de status de uma ordem de serviço.
/// Serve como trilha de auditoria ("quem mudou o quê e quando").
/// </summary>
public class ServiceOrderHistory
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ServiceOrderId { get; private set; }

    /// <summary>Status anterior. Fica nulo no registro de criação da OS.</summary>
    public ServiceOrderStatus? OldStatus { get; private set; }
    public ServiceOrderStatus NewStatus { get; private set; }

    public string? Comment { get; private set; }

    /// <summary>Usuário que realizou a alteração.</summary>
    public Guid ChangedByUserId { get; private set; }
    public DateTime ChangedAt { get; private set; } = DateTime.UtcNow;

    private ServiceOrderHistory() { }

    public ServiceOrderHistory(
        Guid serviceOrderId,
        ServiceOrderStatus? oldStatus,
        ServiceOrderStatus newStatus,
        Guid changedByUserId,
        string? comment)
    {
        ServiceOrderId = serviceOrderId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
        ChangedByUserId = changedByUserId;
        Comment = comment;
    }
}
