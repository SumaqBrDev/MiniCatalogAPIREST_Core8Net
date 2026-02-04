using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Optimization: Hybrid approach using Dictionary for O(1) lookups and List for O(1) retrieval maintaining insertion order.
    // This improves GetById from O(n) to O(1) while preserving the insertion order for GetAll.
    private readonly List<Categoria> _categorias = new();
    private readonly Dictionary<Guid, Categoria> _categoriasDict = new();

    public IEnumerable<Categoria> GetAll() => _categorias;

    public Categoria? GetById(Guid id) => _categoriasDict.TryGetValue(id, out var categoria) ? categoria : null;

    public void Add(Categoria entity)
    {
        // Dictionary.Add throws if the key already exists, ensuring data integrity.
        _categoriasDict.Add(entity.Id, entity);
        _categorias.Add(entity);
    }
}
