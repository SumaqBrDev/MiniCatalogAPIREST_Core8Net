using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Use a Dictionary for O(1) lookups, which is much faster than List.FirstOrDefault() O(n).
    private readonly Dictionary<Guid, Categoria> _categorias = new();
    public IEnumerable<Categoria> GetAll() => _categorias.Values;
    public Categoria? GetById(Guid id) => _categorias.GetValueOrDefault(id);
    public void Add(Categoria entity) => _categorias[entity.Id] = entity;
}
