using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto> 
{ 
    // Optimization: Hybrid approach using Dictionary for O(1) lookups and List for O(1) retrieval maintaining insertion order.
    // This improves GetById from O(n) to O(1) while preserving the insertion order required for pagination in GetAll.
    private readonly List<Produto> _produtos = new(); 
    private readonly Dictionary<Guid, Produto> _produtosDict = new();

    public IEnumerable<Produto> GetAll() => _produtos; 

    public Produto? GetById(Guid id) => _produtosDict.TryGetValue(id, out var produto) ? produto : null;

    public void Add(Produto entity)
    {
        // Dictionary.Add throws if the key already exists, ensuring data integrity.
        _produtosDict.Add(entity.Id, entity);
        _produtos.Add(entity);
    }
}
