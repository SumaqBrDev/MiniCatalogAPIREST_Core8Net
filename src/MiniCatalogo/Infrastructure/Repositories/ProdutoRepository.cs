using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto> 
{ 
    // Hybrid approach: List for O(1) GetAll with insertion order,
    // Dictionary for O(1) GetById lookups.
    private readonly List<Produto> _produtos = new(); 
    private readonly Dictionary<Guid, Produto> _produtosDict = new();

    public IEnumerable<Produto> GetAll() => _produtos; 

    // Optimized GetById: O(1) lookup using Dictionary
    public Produto? GetById(Guid id) => _produtosDict.TryGetValue(id, out var produto) ? produto : null;

    public void Add(Produto entity)
    {
        // Add to Dictionary first; will throw if Guid already exists (explicit behavior)
        _produtosDict.Add(entity.Id, entity);
        _produtos.Add(entity);
    }
}
