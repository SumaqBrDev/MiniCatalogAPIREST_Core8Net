using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto>
{
    // Using a Dictionary for O(1) lookup complexity on GetById, which is a significant
    // performance improvement over List<T>'s O(n) scan.
    private readonly Dictionary<Guid, Produto> _produtos = new();

    public IEnumerable<Produto> GetAll() => _produtos.Values;

    public Produto? GetById(Guid id) => _produtos.GetValueOrDefault(id);

    public void Add(Produto entity) => _produtos[entity.Id] = entity;
}
