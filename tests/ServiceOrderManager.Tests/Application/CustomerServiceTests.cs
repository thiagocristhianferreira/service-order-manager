using FluentAssertions;
using Moq;
using ServiceOrderManager.Application.Common.Exceptions;
using ServiceOrderManager.Application.Common.Interfaces.Persistence;
using ServiceOrderManager.Application.Features.Customers;
using ServiceOrderManager.Application.Features.Customers.Dtos;
using ServiceOrderManager.Application.Features.Customers.Validators;
using ServiceOrderManager.Domain.Entities;
using Xunit;

namespace ServiceOrderManager.Tests.Application;

public class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _customers = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private CustomerService CreateSut() => new(
        _customers.Object,
        _unitOfWork.Object,
        new CreateCustomerRequestValidator(),
        new UpdateCustomerRequestValidator());

    [Fact]
    public async Task Criar_cliente_valido_persiste_e_retorna_resposta()
    {
        _customers.Setup(c => c.DocumentExistsAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var sut = CreateSut();
        var request = new CreateCustomerRequest("Maria", "maria@email.com", "11999999999", "12345678900");

        var response = await sut.CreateAsync(request);

        response.Name.Should().Be("Maria");
        _customers.Verify(c => c.AddAsync(It.IsAny<Customer>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Criar_cliente_com_documento_duplicado_lanca_conflito()
    {
        _customers.Setup(c => c.DocumentExistsAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var sut = CreateSut();
        var request = new CreateCustomerRequest("Maria", "maria@email.com", "11999999999", "12345678900");

        await Assert.ThrowsAsync<ConflictException>(() => sut.CreateAsync(request));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Buscar_cliente_inexistente_lanca_NotFound()
    {
        _customers.Setup(c => c.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var sut = CreateSut();

        await Assert.ThrowsAsync<NotFoundException>(() => sut.GetByIdAsync(Guid.NewGuid()));
    }
}
