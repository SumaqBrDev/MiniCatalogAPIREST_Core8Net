using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto>
{
    // Use a dictionary for O(1) lookups. This is much faster than List.FirstOrDefault() which is O(n).
    private readonly Dictionary<Guid, Produto> _produtos = new();
    public IEnumerable<Produto> GetAll() => _produtos.Values;
    public Produto? GetById(Guid id) => _produtos.GetValueOrDefault(id);
    public void Add(Produto entity) => _produtos[entity.Id] = entity;
}
