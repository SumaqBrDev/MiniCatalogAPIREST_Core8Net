using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Using a Dictionary for O(1) lookups, which is much faster than List's O(n).
    private readonly Dictionary<Guid, Categoria> _categorias = new();
    public IEnumerable<Categoria> GetAll() => _categorias.Values;
    public Categoria? GetById(Guid id) => _categorias.GetValueOrDefault(id);
    // Use the Add method to throw an exception if a key already exists. This prevents silent data overwrites
    // that could occur with the indexer `_categorias[entity.Id] = entity;`.
    public void Add(Categoria entity) => _categorias.Add(entity.Id, entity);
}
