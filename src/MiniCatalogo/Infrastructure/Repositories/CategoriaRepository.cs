using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Maintaining a List to preserve insertion order, which is required for consistency across the API.
    private readonly List<Categoria> _categorias = new();

    // Optimization: Dictionary provides O(1) lookup by ID, significantly faster than O(n) FirstOrDefault search.
    private readonly Dictionary<Guid, Categoria> _categoriasDict = new();

    public IEnumerable<Categoria> GetAll() => _categorias;

    public Categoria? GetById(Guid id) => _categoriasDict.TryGetValue(id, out var categoria) ? categoria : null;

    public void Add(Categoria entity)
    {
        _categorias.Add(entity);
        // Using indexer to avoid potential ArgumentException on duplicate keys,
        // ensuring robustness while maintaining O(1) lookup.
        _categoriasDict[entity.Id] = entity;
    }
}