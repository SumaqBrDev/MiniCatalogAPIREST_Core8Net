using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto>
{
    private readonly Dictionary<Guid, Produto> _produtos = new();
    public IEnumerable<Produto> GetAll() => _produtos.Values;
    public Produto? GetById(Guid id) => _produtos.TryGetValue(id, out var produto) ? produto : null;
    public void Add(Produto entity) => _produtos.Add(entity.Id, entity);
}
