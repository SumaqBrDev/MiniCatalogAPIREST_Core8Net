using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto> 
{ 
    private readonly List<Produto> _produtos = new(); 
    private readonly Dictionary<Guid, Produto> _produtosById = new();
    private readonly object _lock = new();

    // Preserves insertion order for pagination and avoids O(n) lookup by ID.
    // Optimization: O(1) lookup by ID while maintaining O(n) ordered iteration.
    public IEnumerable<Produto> GetAll()
    {
        lock (_lock)
        {
            // Returns a copy to ensure thread-safety during iteration
            return _produtos.ToList();
        }
    }

    public Produto? GetById(Guid id)
    {
        lock (_lock)
        {
            // O(1) lookup instead of O(n) FirstOrDefault
            return _produtosById.GetValueOrDefault(id);
        }
    }

    public void Add(Produto entity)
    {
        lock (_lock)
        {
            // Use Dictionary.Add to throw on duplicate keys as per requirements
            _produtosById.Add(entity.Id, entity);
            _produtos.Add(entity);
        }
    }
}
