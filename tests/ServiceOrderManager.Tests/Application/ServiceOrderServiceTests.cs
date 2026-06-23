using FluentAssertions;
using Moq;
using ServiceOrderManager.Application.Common.Exceptions;
using ServiceOrderManager.Application.Common.Interfaces.Persistence;
using ServiceOrderManager.Application.Common.Interfaces.Security;
using ServiceOrderManager.Application.Features.ServiceOrders;
using ServiceOrderManager.Application.Features.ServiceOrders.Dtos;
using ServiceOrderManager.Application.Features.ServiceOrders.Validators;
using ServiceOrderManager.Domain.Entities;
using ServiceOrderManager.Domain.Enums;
using Xunit;

namespace ServiceOrderManager.Tests.Application;

public class ServiceOrderServiceTests
{
    private readonly Mock<IServiceOrderRepository> _orders = new();
    private readonly Mock<ICustomerRepository> _customers = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    private ServiceOrderService CreateSut() => new(
        _orders.Object,
        _customers.Object,
        _unitOfWork.Object,
        _currentUser.Object,
        new CreateServiceOrderRequestValidator(),
        new UpdateStatusRequestValidator());

    public ServiceOrderServiceTests()
    {
        _currentUser.SetupGet(c => c.Id).Returns(Guid.NewGuid());
    }

    [Fact]
    public async Task Criar_OS_para_cliente_inexistente_lanca_NotFound()
    {
        _customers.Setup(c => c.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var sut = CreateSut();
        var request = new CreateServiceOrderRequest("Título", "Descrição", Guid.NewGuid());

        await Assert.ThrowsAsync<NotFoundException>(() => sut.CreateAsync(request));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Mudar_status_de_OS_inexistente_lanca_NotFound()
    {
        _orders.Setup(o => o.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ServiceOrder?)null);

        var sut = CreateSut();
        var request = new UpdateStatusRequest(ServiceOrderStatus.EmAtendimento, null);

        await Assert.ThrowsAsync<NotFoundException>(() => sut.ChangeStatusAsync(Guid.NewGuid(), request));
    }

    [Fact]
    public async Task Mudar_status_valido_salva_e_retorna_novo_status()
    {
        var order = new ServiceOrder("Título", "Descrição", Guid.NewGuid(), Guid.NewGuid());
        _orders.Setup(o => o.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var sut = CreateSut();
        var response = await sut.ChangeStatusAsync(
            order.Id,
            new UpdateStatusRequest(ServiceOrderStatus.EmAtendimento, "comecei"));

        response.Status.Should().Be(ServiceOrderStatus.EmAtendimento);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
