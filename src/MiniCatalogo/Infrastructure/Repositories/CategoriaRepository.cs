using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Performance: Switched from List<T> to Dictionary<Guid, T> for O(1) lookups.
    // .NET 8+ Dictionary preserves insertion order, so GetAll() remains consistent.
    private readonly Dictionary<Guid, Categoria> _categorias = new();

    public IEnumerable<Categoria> GetAll() => _categorias.Values;

    public Categoria? GetById(Guid id) => _categorias.TryGetValue(id, out var categoria) ? categoria : null;

    public void Add(Categoria entity) => _categorias[entity.Id] = entity;
}
