using System;
namespace Core;

public class Repositorio<T> where T : class, Models.IIdentificavel
{
    private readonly List<T> _itens = new List<T>();
    public void Adicionar(T item)
    {
        _itens.Add(item);
    }
    public void Remover(int id)
    {
        var item = _itens.FirstOrDefault(i => i.Id == id);
        if (item != null)
        {
            _itens.Remove(item);
        }
    }
    public T? ObterPorId(int id)
    {
        return _itens.FirstOrDefault(i => i.Id == id);
    }
    public List<T> ObterTodos()
    {
        return _itens;
    }
    public bool Existe(int id)
    {
        return _itens.Any(i => i.Id == id);
    }
    public bool RemoverPorId(int id)
    {
        var item = ObterPorId(id);
        if (item != null)
        {
            _itens.Remove(item);
            return true;
        }
        return false;
    }
}
