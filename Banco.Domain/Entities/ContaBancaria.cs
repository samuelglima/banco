namespace Banco.Domain.Entities;

public class ContaBancaria
{
    public Guid Id { get; private set; }
    public string Numero { get; private set; }
    public decimal Saldo { get; private set; }

    public ContaBancaria(Guid id, string numero, decimal saldoInicial)
    {
        Id = id;
        Numero = numero;
        Saldo = saldoInicial;
    }

    public void Debitar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Valor inválido.");

        if (Saldo < valor)
            throw new InvalidOperationException("Saldo insuficiente.");

        Saldo -= valor;
    }

    public void Creditar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Valor inválido.");

        Saldo += valor;
    }
}
