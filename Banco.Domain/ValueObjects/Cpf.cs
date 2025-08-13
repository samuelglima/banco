namespace Banco.Domain.ValueObjects;

public class Cpf
{
    public string Numero { get; }

    public Cpf(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero) || numero.Length != 11)
            throw new ArgumentException("CPF inválido.");

        Numero = numero;
    }

    public override string ToString() => Numero;
}
