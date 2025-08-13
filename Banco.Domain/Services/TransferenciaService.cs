using Banco.Domain.Entities;

namespace Banco.Domain.Services;

public class TransferenciaService
{
    public void Transferir(ContaBancaria origem, ContaBancaria destino, decimal valor)
    {
        origem.Debitar(valor);
        destino.Creditar(valor);
    }
}
