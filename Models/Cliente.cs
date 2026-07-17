using System;
namespace Models;


public class Cliente : IIdentificavel
{
    public int Id { get; init; }

    public required string Nome { get; init; }

    public required string CPF { get; init; }
    public required int Idade { get; set; }

    public string? Email { get; set; }

    public string? Telefone { get; set; }

    public DateTime DataCadastro { get; init; } = DateTime.Now;


    public override string ToString()
    {
        return $"Id: {Id}, Nome: {Nome}, CPF: {CPF}";
    }
}
