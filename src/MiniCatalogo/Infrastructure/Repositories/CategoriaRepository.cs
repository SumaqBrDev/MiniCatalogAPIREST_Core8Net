using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    private readonly List<Categoria> _categorias = new();
    private readonly Dictionary<Guid, Categoria> _categoriasById = new();
    private readonly object _lock = new();

    // Preserves insertion order for pagination and avoids O(n) lookup by ID.
    // Optimization: O(1) lookup by ID while maintaining O(n) ordered iteration.
    public IEnumerable<Categoria> GetAll()
    {
        lock (_lock)
        {
            // Returns a copy to ensure thread-safety during iteration
            return _categorias.ToList();
        }
    }

    public Categoria? GetById(Guid id)
    {
        lock (_lock)
        {
            // O(1) lookup instead of O(n) FirstOrDefault
            return _categoriasById.GetValueOrDefault(id);
        }
    }

    public void Add(Categoria entity)
    {
        lock (_lock)
        {
            // Use Dictionary.Add to throw on duplicate keys as per requirements
            _categoriasById.Add(entity.Id, entity);
            _categorias.Add(entity);
        }
    }
}
