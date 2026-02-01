using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto> 
{ 
    // Hybrid pattern: List maintains insertion order for pagination/GetAll,
    // while Dictionary provides O(1) lookups by ID.
    private readonly List<Produto> _produtosList = new();
    private readonly Dictionary<Guid, Produto> _produtosDict = new();

    public IEnumerable<Produto> GetAll() => _produtosList;

    // Optimized: O(1) lookup instead of O(n) linear search
    public Produto? GetById(Guid id) => _produtosDict.TryGetValue(id, out var produto) ? produto : null;

    public void Add(Produto entity)
    {
        // Enforce uniqueness and O(1) insertion
        // Using .Add() ensures an exception is thrown on duplicate keys as per requirements
        _produtosDict.Add(entity.Id, entity);
        _produtosList.Add(entity);
    }
}
