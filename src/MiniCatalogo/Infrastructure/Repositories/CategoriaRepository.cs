using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Optimization: Switched from List<T> to Dictionary<Guid, T> for O(1) lookups.
    private readonly Dictionary<Guid, Categoria> _categorias = new();
    public IEnumerable<Categoria> GetAll() => _categorias.Values;
    public Categoria? GetById(Guid id)
    {
        _categorias.TryGetValue(id, out var categoria);
        return categoria;
    }
    public void Add(Categoria entity) => _categorias[entity.Id] = entity;
}
