using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto> 
{ 
    // Optimization: Using Dictionary for O(1) GetById lookups and List for guaranteed insertion order.
    private readonly List<Produto> _produtosOrder = new();
    private readonly Dictionary<Guid, Produto> _produtosMap = new();

    public IEnumerable<Produto> GetAll() => _produtosOrder;

    public Produto? GetById(Guid id) => _produtosMap.GetValueOrDefault(id);

    public void Add(Produto entity)
    {
        // Enforce uniqueness by using Dictionary.Add, which throws if the key already exists.
        // This follows the project convention of explicit failure on duplicate IDs.
        _produtosMap.Add(entity.Id, entity);
        _produtosOrder.Add(entity);
    }
}
