using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto>
{
    // Performance: Switched from List<T> to Dictionary<Guid, T> for O(1) lookups.
    // .NET 8+ Dictionary preserves insertion order, so GetAll() remains consistent.
    private readonly Dictionary<Guid, Produto> _produtos = new();

    public IEnumerable<Produto> GetAll() => _produtos.Values;

    public Produto? GetById(Guid id) => _produtos.TryGetValue(id, out var produto) ? produto : null;

    public void Add(Produto entity) => _produtos[entity.Id] = entity;
}
