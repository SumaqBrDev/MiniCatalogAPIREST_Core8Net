using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto>
{
    // Using a dictionary for O(1) lookups, which is much faster than List<T>.FirstOrDefault() at O(n).
    private readonly Dictionary<Guid, Produto> _produtos = new();
    public IEnumerable<Produto> GetAll() => _produtos.Values;
    public Produto? GetById(Guid id) => _produtos.TryGetValue(id, out var produto) ? produto : null;
    public void Add(Produto entity) => _produtos[entity.Id] = entity;
}
