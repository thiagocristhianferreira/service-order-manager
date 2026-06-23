using FluentAssertions;
using Moq;
using ServiceOrderManager.Application.Common.Exceptions;
using ServiceOrderManager.Application.Common.Interfaces.Persistence;
using ServiceOrderManager.Application.Common.Interfaces.Security;
using ServiceOrderManager.Application.Features.Auth;
using ServiceOrderManager.Application.Features.Auth.Dtos;
using ServiceOrderManager.Application.Features.Auth.Validators;
using ServiceOrderManager.Domain.Entities;
using Xunit;

namespace ServiceOrderManager.Tests.Application;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenGenerator> _jwt = new();

    private AuthService CreateSut() => new(
        _users.Object,
        _unitOfWork.Object,
        _passwordHasher.Object,
        _jwt.Object,
        new RegisterRequestValidator(),
        new LoginRequestValidator());

    public AuthServiceTests()
    {
        _jwt.Setup(j => j.GenerateToken(It.IsAny<User>()))
            .Returns(("fake-token", DateTime.UtcNow.AddHours(1)));
        _passwordHasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
    }

    [Fact]
    public async Task Register_com_dados_validos_persiste_usuario_e_devolve_token()
    {
        _users.Setup(u => u.EmailExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var sut = CreateSut();
        var response = await sut.RegisterAsync(new RegisterRequest("Thiago", "thiago@email.com", "123456"));

        response.Token.Should().Be("fake-token");
        response.User.Email.Should().Be("thiago@email.com");
        _users.Verify(u => u.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_com_email_ja_existente_lanca_conflito()
    {
        _users.Setup(u => u.EmailExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var sut = CreateSut();
        var act = () => sut.RegisterAsync(new RegisterRequest("Thiago", "thiago@email.com", "123456"));

        await act.Should().ThrowAsync<ConflictException>();
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Login_com_senha_correta_devolve_token()
    {
        var user = new User("Thiago", "thiago@email.com", "hashed");
        _users.Setup(u => u.GetByEmailAsync("thiago@email.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasher.Setup(h => h.Verify("123456", "hashed")).Returns(true);

        var sut = CreateSut();
        var response = await sut.LoginAsync(new LoginRequest("thiago@email.com", "123456"));

        response.Token.Should().Be("fake-token");
    }

    [Fact]
    public async Task Login_com_senha_errada_lanca_nao_autorizado()
    {
        var user = new User("Thiago", "thiago@email.com", "hashed");
        _users.Setup(u => u.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        var sut = CreateSut();
        var act = () => sut.LoginAsync(new LoginRequest("thiago@email.com", "senha-errada"));

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Login_com_email_inexistente_lanca_nao_autorizado()
    {
        _users.Setup(u => u.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var sut = CreateSut();
        var act = () => sut.LoginAsync(new LoginRequest("naoexiste@email.com", "123456"));

        await act.Should().ThrowAsync<UnauthorizedException>();
    }
}
