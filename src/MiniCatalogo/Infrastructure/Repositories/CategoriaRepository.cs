using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Using a Dictionary for O(1) lookup complexity on GetById, which is a significant
    // performance improvement over List<T>'s O(n) scan.
    private readonly Dictionary<Guid, Categoria> _categorias = new();

    public IEnumerable<Categoria> GetAll() => _categorias.Values;

    public Categoria? GetById(Guid id) => _categorias.GetValueOrDefault(id);

    public void Add(Categoria entity) => _categorias[entity.Id] = entity;
}
