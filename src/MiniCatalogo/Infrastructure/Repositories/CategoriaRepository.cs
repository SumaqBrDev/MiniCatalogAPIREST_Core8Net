using MiniCatalogo.Domain.Entities; 

namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Hybrid pattern: List maintains insertion order for pagination/GetAll,
    // while Dictionary provides O(1) lookups by ID.
    private readonly List<Categoria> _categoriasList = new();
    private readonly Dictionary<Guid, Categoria> _categoriasDict = new();

    public IEnumerable<Categoria> GetAll() => _categoriasList;

    // Optimized: O(1) lookup instead of O(n) linear search
    public Categoria? GetById(Guid id) => _categoriasDict.TryGetValue(id, out var categoria) ? categoria : null;

    public void Add(Categoria entity)
    {
        // Enforce uniqueness and O(1) insertion
        // Using .Add() ensures an exception is thrown on duplicate keys as per requirements
        _categoriasDict.Add(entity.Id, entity);
        _categoriasList.Add(entity);
    }
}
