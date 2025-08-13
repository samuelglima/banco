using Banco.Application.DTOs;
using Banco.Domain.Interfaces;
using Banco.Domain.Services;

namespace Banco.Application.Services;

public class TransferenciaAppService
{
    private readonly IContaBancariaRepository _repo;
    private readonly TransferenciaService _service;

    public TransferenciaAppService(IContaBancariaRepository repo, TransferenciaService service)
    {
        _repo = repo;
        _service = service;
    }

    public void Executar(TransferenciaDto dto)
    {
        var contaOrigem = _repo.ObterPorId(dto.ContaOrigemId);
        var contaDestino = _repo.ObterPorId(dto.ContaDestinoId);

        _service.Transferir(contaOrigem, contaDestino, dto.Valor);

        _repo.Salvar(contaOrigem);
        _repo.Salvar(contaDestino);
    }
}
