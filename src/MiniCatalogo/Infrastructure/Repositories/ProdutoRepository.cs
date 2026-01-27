using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto>
{
    // Using a Dictionary for O(1) lookups, which is much faster than List's O(n).
    private readonly Dictionary<Guid, Produto> _produtos = new();
    public IEnumerable<Produto> GetAll() => _produtos.Values;
    public Produto? GetById(Guid id) => _produtos.GetValueOrDefault(id);
    // Use the Add method to throw an exception if a key already exists. This prevents silent data overwrites
    // that could occur with the indexer `_produtos[entity.Id] = entity;`.
    public void Add(Produto entity) => _produtos.Add(entity.Id, entity);
}
