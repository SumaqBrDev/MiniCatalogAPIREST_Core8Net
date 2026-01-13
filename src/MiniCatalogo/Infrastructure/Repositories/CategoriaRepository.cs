using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Optimization: Switched from List<T> to Dictionary<Guid, T> for O(1) lookups.
    // The previous List<T>.FirstOrDefault() for GetById was an O(n) operation.
    private readonly Dictionary<Guid, Categoria> _categorias = new();
    public IEnumerable<Categoria> GetAll() => _categorias.Values;
    public Categoria? GetById(Guid id) => _categorias.GetValueOrDefault(id);
    public void Add(Categoria entity) => _categorias.Add(entity.Id, entity);
}
