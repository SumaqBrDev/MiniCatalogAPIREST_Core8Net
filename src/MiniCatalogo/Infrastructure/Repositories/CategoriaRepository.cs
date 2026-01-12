using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Optimization: Switched from List<T> to Dictionary<Guid, T> for O(1) lookups.
    // Before: GetById was O(n), scanning the list.
    // After: GetById is O(1) on average, a direct dictionary lookup.
    private readonly Dictionary<Guid, Categoria> _categorias = new();
    public IEnumerable<Categoria> GetAll() => _categorias.Values;
    public Categoria? GetById(Guid id) => _categorias.GetValueOrDefault(id);
    public void Add(Categoria entity) => _categorias.Add(entity.Id, entity);
}
