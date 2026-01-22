using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto>
{
    // Optimization: Using a Dictionary for O(1) lookup by ID, which is much faster than List.FirstOrDefault() in larger datasets.
    private readonly Dictionary<Guid, Produto> _produtos = new();
    public IEnumerable<Produto> GetAll() => _produtos.Values;
    public Produto? GetById(Guid id) => _produtos.GetValueOrDefault(id);
    public void Add(Produto entity) => _produtos[entity.Id] = entity;
}
