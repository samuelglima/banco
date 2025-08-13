using Banco.Domain.Entities;
using Xunit;

public class ContaBancariaTests
{
    [Fact]
    public void Debitar_DeveDiminuirSaldo_QuandoValorValido()
    {
        var conta = new ContaBancaria(Guid.NewGuid(), "123", 500);

        conta.Debitar(100);

        Assert.Equal(400, conta.Saldo);
    }

    [Fact]
    public void Debitar_DeveLancarExcecao_QuandoSaldoInsuficiente()
    {
        var conta = new ContaBancaria(Guid.NewGuid(), "123", 50);

        Assert.Throws<InvalidOperationException>(() => conta.Debitar(100));
    }

    [Fact]
    public void Creditar_DeveAumentarSaldo_QuandoValorValido()
    {
        var conta = new ContaBancaria(Guid.NewGuid(), "123", 200);

        conta.Creditar(50);

        Assert.Equal(250, conta.Saldo);
    }
}
