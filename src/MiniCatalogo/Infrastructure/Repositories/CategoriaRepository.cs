using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    private readonly List<Categoria> _categorias = new();
    // Using a hybrid approach: List preserves insertion order for pagination,
    // while Dictionary provides O(1) lookups by Id.
    private readonly Dictionary<Guid, Categoria> _categoriasDict = new();

    public IEnumerable<Categoria> GetAll() => _categorias;

    // Optimized GetById from O(n) to O(1) lookup
    public Categoria? GetById(Guid id) => _categoriasDict.GetValueOrDefault(id);

    public void Add(Categoria entity)
    {
        // Dictionary.Add enforces uniqueness and throws if the Id already exists.
        _categoriasDict.Add(entity.Id, entity);
        _categorias.Add(entity);
    }
}
