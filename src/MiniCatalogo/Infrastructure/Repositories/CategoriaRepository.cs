using MiniCatalogo.Domain.Entities; 

namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Optimization: Using Dictionary for O(1) GetById lookups and List for guaranteed insertion order.
    private readonly List<Categoria> _categoriasOrder = new();
    private readonly Dictionary<Guid, Categoria> _categoriasMap = new();

    public IEnumerable<Categoria> GetAll() => _categoriasOrder;

    public Categoria? GetById(Guid id) => _categoriasMap.GetValueOrDefault(id);

    public void Add(Categoria entity)
    {
        // Enforce uniqueness by using Dictionary.Add, which throws if the key already exists.
        // This follows the project convention of explicit failure on duplicate IDs.
        _categoriasMap.Add(entity.Id, entity);
        _categoriasOrder.Add(entity);
    }
}
