using Banco.Domain.Entities;

namespace Banco.Domain.Interfaces;

public interface IContaBancariaRepository
{
    ContaBancaria ObterPorId(Guid id);
    void Salvar(ContaBancaria conta);
}
