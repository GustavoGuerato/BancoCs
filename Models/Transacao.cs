using System;
namespace Models;

public class Transacao : IIdentificavel
{
    public int Id { get; init; }
    public required int ClienteId { get; init; }
    public required decimal Valor { get; init; }
    public required DateTime DataTransacao { get; init; }
    public required string TipoTransacao { get; init; }
    public override string ToString()
    {
        return $"Id: {Id}, ClienteId: {ClienteId}, Valor: {Valor}, DataTransacao: {DataTransacao}";
    }
}
