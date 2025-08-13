using Banco.Domain.Entities;
using Banco.Domain.Interfaces;

namespace Banco.Infrastructure.Repositories;

public class ContaBancariaRepository : IContaBancariaRepository
{
    private readonly List<ContaBancaria> _contas = new();

    public ContaBancaria ObterPorId(Guid id)
        => _contas.FirstOrDefault(c => c.Id == id)
           ?? throw new Exception("Conta não encontrada");

    public void Salvar(ContaBancaria conta)
    {
        var existente = _contas.FirstOrDefault(c => c.Id == conta.Id);
        if (existente != null)
            _contas.Remove(existente);

        _contas.Add(conta);
    }
}
