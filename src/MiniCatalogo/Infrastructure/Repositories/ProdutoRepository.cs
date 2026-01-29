using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto>
{
    // Optimization: Use Dictionary for O(1) lookup by Id.
    private readonly Dictionary<Guid, Produto> _produtos = new();

    // As .NET 8 Dictionary preserves insertion order, this is safe for pagination.
    public IEnumerable<Produto> GetAll() => _produtos.Values;

    public Produto? GetById(Guid id) => _produtos.GetValueOrDefault(id);

    public void Add(Produto entity) => _produtos.Add(entity.Id, entity);
}
