using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Optimization: Use Dictionary for O(1) lookup by Id.
    private readonly Dictionary<Guid, Categoria> _categorias = new();

    // As .NET 8 Dictionary preserves insertion order, this is safe for pagination.
    public IEnumerable<Categoria> GetAll() => _categorias.Values;

    public Categoria? GetById(Guid id) => _categorias.GetValueOrDefault(id);

    public void Add(Categoria entity) => _categorias.Add(entity.Id, entity);
}
