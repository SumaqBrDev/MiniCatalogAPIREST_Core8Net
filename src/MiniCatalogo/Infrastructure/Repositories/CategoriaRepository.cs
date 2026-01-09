using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Using a dictionary for O(1) lookups, which is much faster than List<T>.FirstOrDefault() at O(n).
    private readonly Dictionary<Guid, Categoria> _categorias = new();
    public IEnumerable<Categoria> GetAll() => _categorias.Values;
    public Categoria? GetById(Guid id) => _categorias.TryGetValue(id, out var categoria) ? categoria : null;
    public void Add(Categoria entity) => _categorias[entity.Id] = entity;
}
