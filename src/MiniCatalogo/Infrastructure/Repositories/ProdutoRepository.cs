using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto>
{
    // Optimization: Switched from List<T> to Dictionary<Guid, T> for O(1) lookups.
    // The previous List<T>.FirstOrDefault() for GetById was an O(n) operation.
    private readonly Dictionary<Guid, Produto> _produtos = new();
    public IEnumerable<Produto> GetAll() => _produtos.Values;
    public Produto? GetById(Guid id) => _produtos.GetValueOrDefault(id);
    public void Add(Produto entity) => _produtos.Add(entity.Id, entity);
}
