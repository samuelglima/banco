using Banco.Domain.Entities;
using Banco.Domain.Services;
using Xunit;

public class TransferenciaServiceTests
{
    [Fact]
    public void Transferir_DeveMoverValorEntreContas()
    {
        var contaOrigem = new ContaBancaria(Guid.NewGuid(), "001", 300);
        var contaDestino = new ContaBancaria(Guid.NewGuid(), "002", 100);
        var service = new TransferenciaService();

        service.Transferir(contaOrigem, contaDestino, 150);

        Assert.Equal(150, contaOrigem.Saldo);
        Assert.Equal(250, contaDestino.Saldo);
    }
}
