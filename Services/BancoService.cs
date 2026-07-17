using System;
using Core;
using Models;
namespace Services;

public class BancoService
{
    private readonly Repositorio<Cliente> _clienteRepositorio;

    public BancoService(Repositorio<Cliente> clienteRepositorio)
    {
        _clienteRepositorio = clienteRepositorio;
    }
    public Result<Cliente> CadastrarCliente(Cliente cliente)
    {
        if (cliente == null)
        {
            return Result<Cliente>.Failure("Cliente n�o pode ser nulo.");
        }
        var clientesExistentes = _clienteRepositorio.ObterTodos();
        bool CpfJaExiste = clientesExistentes.Any(c => c.CPF == cliente.CPF);

        if (string.IsNullOrWhiteSpace(cliente.Nome))
        {
            return Result<Cliente>.Failure("Nome do cliente n�o pode ser vazio.");
        }
        if (cliente.Idade < 18)
        {
            return Result<Cliente>.Failure("Cliente deve ser maior de idade.");
        }
        if (cliente.Id <= 0)
        {
            return Result<Cliente>.Failure("Id do cliente n�o pode ser negativo.");
        }
        if (CpfJaExiste)
        {
            return Result<Cliente>.Failure("CPF j� cadastrado.");
        }

        _clienteRepositorio.Adicionar(cliente);
        return Result<Cliente>.Success(cliente);
    }
    public Result<Cliente> ObterClientePorId(int id)
    {
        var cliente = _clienteRepositorio.ObterPorId(id);
        if (cliente == null)
        {
            return Result<Cliente>.Failure("Cliente n�o encontrado.");
        }
        return Result<Cliente>.Success(cliente);
    }
    public Result<List<Cliente>> ObterTodosClientes()
    {
        var clientes = _clienteRepositorio.ObterTodos();
        return Result<List<Cliente>>.Success(clientes);
    }
    public Result<Cliente> DeletarCliente(int id)
    {
        var cliente = _clienteRepositorio.ObterPorId(id);
        if (cliente == null)
        {
            return Result<Cliente>.Failure("Cliente n�o encontrado.");
        }
        _clienteRepositorio.Remover(id);
        return Result<Cliente>.Success(cliente);
    }
    public Result<Cliente> Depositar(int id, decimal valor)
    {
        var cliente = _clienteRepositorio.ObterPorId(id);
        if (cliente == null)
        {
            return Result<Cliente>.Failure("Cliente n�o encontrado.");
        }
        if (valor <= 0)
        {
            return Result<Cliente>.Failure("Valor do dep�sito deve ser maior que zero.");
        }
        return Result<Cliente>.Success(cliente);
    }
    public Result<Cliente> Sacar(int id, decimal valor)
    {
        var cliente = _clienteRepositorio.ObterPorId(id);
        if (cliente == null)
        {
            return Result<Cliente>.Failure("Cliente n�o encontrado.");
        }
        if (valor <= 0)
        {
            return Result<Cliente>.Failure("Valor do saque deve ser maior que zero.");
        }
        return Result<Cliente>.Success(cliente);
    }
    public Result<Cliente> Transferir(int idOrigem, int idDestino, decimal valor)
    {
        var clienteOrigem = _clienteRepositorio.ObterPorId(idOrigem);
        if (clienteOrigem == null)
        {
            return Result<Cliente>.Failure("Cliente de origem n�o encontrado.");
        }
        var clienteDestino = _clienteRepositorio.ObterPorId(idDestino);
        if (clienteDestino == null)
        {
            return Result<Cliente>.Failure("Cliente de destino n�o encontrado.");
        }
        if (valor <= 0)
        {
            return Result<Cliente>.Failure("Valor da transfer�ncia deve ser maior que zero.");
        }
        return Result<Cliente>.Success(clienteOrigem);
    }
}
