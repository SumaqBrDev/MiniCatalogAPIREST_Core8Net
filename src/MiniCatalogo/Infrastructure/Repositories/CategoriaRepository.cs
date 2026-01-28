using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    private readonly Dictionary<Guid, Categoria> _categorias = new();

    public IEnumerable<Categoria> GetAll() => _categorias.Values;

    public Categoria? GetById(Guid id)
    {
        _categorias.TryGetValue(id, out var categoria);
        return categoria;
    }

    public void Add(Categoria entity)
    {
        // Use Add instead of indexer to throw on duplicate key.
        _categorias.Add(entity.Id, entity);
    }
}
