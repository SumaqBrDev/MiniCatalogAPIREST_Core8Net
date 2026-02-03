using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto> 
{ 
    private readonly List<Produto> _produtos = new();
    // Using a hybrid approach: List preserves insertion order for pagination,
    // while Dictionary provides O(1) lookups by Id.
    private readonly Dictionary<Guid, Produto> _produtosDict = new();

    public IEnumerable<Produto> GetAll() => _produtos; 

    // Optimized GetById from O(n) to O(1) lookup
    public Produto? GetById(Guid id) => _produtosDict.GetValueOrDefault(id);

    public void Add(Produto entity)
    {
        // Dictionary.Add enforces uniqueness and throws if the Id already exists.
        _produtosDict.Add(entity.Id, entity);
        _produtos.Add(entity);
    }
}
