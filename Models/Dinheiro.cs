using System;
namespace Models;

public readonly record struct Dinheiro(decimal Valor)
{
    public Dinheiro Somar(Dinheiro outro)
    => new Dinheiro(Valor + outro.Valor);

    public Dinheiro Subtrair(Dinheiro outro)
    => new Dinheiro(Valor - outro.Valor);

    public bool EhPositivo()
    => Valor >= 0;


    public override string ToString()
        => Valor.ToString("C");
}
