using System;
namespace Models;


public class ContaBancaria : IIdentificavel
{
    public int Id { get; init; }
    public required string NumeroConta { get; init; }
    public required string Agencia { get; init; }
    public decimal Saldo { get; private set; }
    public void Depositar(decimal valor)
    {
        if (valor <= 0)
        {
            throw new ArgumentException("O valor do dep�sito deve ser maior que zero.");
        }
        Saldo += valor;
    }
    public void Sacar(decimal valor)
    {
        if (valor <= 0)
        {
            throw new ArgumentException("O valor do saque deve ser maior que zero.");
        }
        if (valor > Saldo)
        {
            throw new InvalidOperationException("Saldo insuficiente para o saque.");
        }
        Saldo -= valor;
    }
    public override string ToString()
    {
        return $"Id: {Id}, N�mero da Conta: {NumeroConta}, Ag�ncia: {Agencia}, Saldo: {Saldo:C}";
    }
}

public interface IIdentificavel
{
    int Id { get; }
}
