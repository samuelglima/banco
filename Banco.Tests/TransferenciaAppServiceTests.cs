using Banco.Application.DTOs;
using Banco.Application.Services;
using Banco.Domain.Entities;
using Banco.Domain.Interfaces;
using Banco.Domain.Services;
using Moq;
using Xunit;

public class TransferenciaAppServiceTests
{
    [Fact]
    public void Executar_DeveTransferirValorEChamarSalvar()
    {
        var repoMock = new Mock<IContaBancariaRepository>();

        var contaOrigem = new ContaBancaria(Guid.NewGuid(), "001", 300);
        var contaDestino = new ContaBancaria(Guid.NewGuid(), "002", 100);

        repoMock.Setup(r => r.ObterPorId(contaOrigem.Id)).Returns(contaOrigem);
        repoMock.Setup(r => r.ObterPorId(contaDestino.Id)).Returns(contaDestino);

        var appService = new TransferenciaAppService(repoMock.Object, new TransferenciaService());

        var dto = new TransferenciaDto(contaOrigem.Id, contaDestino.Id, 150);

        appService.Executar(dto);

        repoMock.Verify(r => r.Salvar(contaOrigem), Times.Once);
        repoMock.Verify(r => r.Salvar(contaDestino), Times.Once);
        Assert.Equal(150, contaOrigem.Saldo);
        Assert.Equal(250, contaDestino.Saldo);
    }
}
