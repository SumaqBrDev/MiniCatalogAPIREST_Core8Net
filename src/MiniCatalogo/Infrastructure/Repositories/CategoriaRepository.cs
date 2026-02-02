using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Hybrid approach: List for O(1) GetAll with insertion order,
    // Dictionary for O(1) GetById lookups.
    private readonly List<Categoria> _categorias = new();
    private readonly Dictionary<Guid, Categoria> _categoriasDict = new();

    public IEnumerable<Categoria> GetAll() => _categorias;

    // Optimized GetById: O(1) lookup using Dictionary
    public Categoria? GetById(Guid id) => _categoriasDict.TryGetValue(id, out var categoria) ? categoria : null;

    public void Add(Categoria entity)
    {
        // Add to Dictionary first; will throw if Guid already exists (explicit behavior)
        _categoriasDict.Add(entity.Id, entity);
        _categorias.Add(entity);
    }
}
