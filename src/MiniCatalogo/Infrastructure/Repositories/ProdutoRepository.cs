using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto> 
{ 
    // Maintaining a List to preserve insertion order, which is required for pagination logic.
    private readonly List<Produto> _produtos = new(); 

    // Optimization: Dictionary provides O(1) lookup by ID, significantly faster than O(n) FirstOrDefault search.
    private readonly Dictionary<Guid, Produto> _produtosDict = new();

    public IEnumerable<Produto> GetAll() => _produtos; 

    public Produto? GetById(Guid id) => _produtosDict.TryGetValue(id, out var produto) ? produto : null;

    public void Add(Produto entity)
    {
        _produtos.Add(entity);
        // Using indexer to avoid potential ArgumentException on duplicate keys,
        // ensuring robustness while maintaining O(1) lookup.
        _produtosDict[entity.Id] = entity;
    }
}