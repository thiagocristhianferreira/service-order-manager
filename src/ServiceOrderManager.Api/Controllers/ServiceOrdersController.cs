using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceOrderManager.Application.Features.ServiceOrders;
using ServiceOrderManager.Application.Features.ServiceOrders.Dtos;

namespace ServiceOrderManager.Api.Controllers;

[ApiController]
[Route("service-orders")]
[Authorize]
public class ServiceOrdersController : ControllerBase
{
    private readonly IServiceOrderService _serviceOrderService;

    public ServiceOrdersController(IServiceOrderService serviceOrderService)
        => _serviceOrderService = serviceOrderService;

    /// <summary>Lista todas as ordens de serviço.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ServiceOrderResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServiceOrderResponse>>> GetAll(CancellationToken cancellationToken)
        => Ok(await _serviceOrderService.GetAllAsync(cancellationToken));

    /// <summary>Busca uma ordem de serviço pelo id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ServiceOrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceOrderResponse>> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await _serviceOrderService.GetByIdAsync(id, cancellationToken));

    /// <summary>Abre uma nova ordem de serviço (já nasce com status Aberta).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ServiceOrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceOrderResponse>> Create(CreateServiceOrderRequest request, CancellationToken cancellationToken)
    {
        var created = await _serviceOrderService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Muda o status da OS respeitando as transições permitidas.</summary>
    [HttpPut("{id:guid}/status")]
    [ProducesResponseType(typeof(ServiceOrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceOrderResponse>> ChangeStatus(Guid id, UpdateStatusRequest request, CancellationToken cancellationToken)
        => Ok(await _serviceOrderService.ChangeStatusAsync(id, request, cancellationToken));

    /// <summary>Lista o histórico de mudanças de status da OS.</summary>
    [HttpGet("{id:guid}/history")]
    [ProducesResponseType(typeof(IReadOnlyList<ServiceOrderHistoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ServiceOrderHistoryResponse>>> GetHistory(Guid id, CancellationToken cancellationToken)
        => Ok(await _serviceOrderService.GetHistoryAsync(id, cancellationToken));
}
