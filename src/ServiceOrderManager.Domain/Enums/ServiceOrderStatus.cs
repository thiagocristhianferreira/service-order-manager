namespace ServiceOrderManager.Domain.Enums;

/// <summary>
/// Situações possíveis de uma ordem de serviço ao longo do seu ciclo de vida.
/// </summary>
public enum ServiceOrderStatus
{
    Aberta = 0,
    EmAtendimento = 1,
    Concluida = 2,
    Cancelada = 3
}
