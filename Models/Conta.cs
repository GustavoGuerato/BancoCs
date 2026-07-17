using System;

namespace Models;

public class Conta : IIdentificavel
{
  public int Id { get; set; }

  public Cliente Cliente { get; set; } = null!;
  public string Numero { get; set; } = "";
  public decimal Saldo { get; private set; }
}
