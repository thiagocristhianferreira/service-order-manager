using FluentAssertions;
using ServiceOrderManager.Domain.Entities;
using ServiceOrderManager.Domain.Enums;
using ServiceOrderManager.Domain.Exceptions;
using Xunit;

namespace ServiceOrderManager.Tests.Domain;

public class ServiceOrderTests
{
    private static ServiceOrder NewOrder() =>
        new("Troca de tela", "Tela trincada", Guid.NewGuid(), Guid.NewGuid());

    [Fact]
    public void Nova_OS_nasce_aberta_e_com_um_registro_no_historico()
    {
        var order = NewOrder();

        order.Status.Should().Be(ServiceOrderStatus.Aberta);
        order.History.Should().HaveCount(1);
        order.History.First().NewStatus.Should().Be(ServiceOrderStatus.Aberta);
        order.History.First().OldStatus.Should().BeNull();
    }

    [Fact]
    public void Mudar_de_Aberta_para_EmAtendimento_atualiza_status_e_gera_historico()
    {
        var order = NewOrder();
        var userId = Guid.NewGuid();

        order.ChangeStatus(ServiceOrderStatus.EmAtendimento, userId, "iniciando atendimento");

        order.Status.Should().Be(ServiceOrderStatus.EmAtendimento);
        order.History.Should().HaveCount(2);
        order.History.Last().OldStatus.Should().Be(ServiceOrderStatus.Aberta);
        order.History.Last().NewStatus.Should().Be(ServiceOrderStatus.EmAtendimento);
        order.History.Last().ChangedByUserId.Should().Be(userId);
    }

    [Fact]
    public void Concluir_define_data_de_fechamento()
    {
        var order = NewOrder();
        order.ChangeStatus(ServiceOrderStatus.EmAtendimento, Guid.NewGuid(), null);

        order.ChangeStatus(ServiceOrderStatus.Concluida, Guid.NewGuid(), "feito");

        order.Status.Should().Be(ServiceOrderStatus.Concluida);
        order.ClosedAt.Should().NotBeNull();
    }

    [Fact]
    public void Nao_permite_pular_de_Aberta_direto_para_Concluida()
    {
        var order = NewOrder();

        var act = () => order.ChangeStatus(ServiceOrderStatus.Concluida, Guid.NewGuid(), null);

        act.Should().Throw<DomainException>();
        order.Status.Should().Be(ServiceOrderStatus.Aberta);
    }

    [Fact]
    public void Nao_permite_mudar_status_de_uma_OS_cancelada()
    {
        var order = NewOrder();
        order.ChangeStatus(ServiceOrderStatus.Cancelada, Guid.NewGuid(), "cliente desistiu");

        var act = () => order.ChangeStatus(ServiceOrderStatus.EmAtendimento, Guid.NewGuid(), null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Nao_permite_mudar_para_o_mesmo_status()
    {
        var order = NewOrder();

        var act = () => order.ChangeStatus(ServiceOrderStatus.Aberta, Guid.NewGuid(), null);

        act.Should().Throw<DomainException>();
    }
}
