using MiniCatalogo.Domain.Entities;
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    private readonly Dictionary<Guid, Categoria> _categorias = new();
    public IEnumerable<Categoria> GetAll() => _categorias.Values;
    public Categoria? GetById(Guid id) => _categorias.TryGetValue(id, out var categoria) ? categoria : null;
    public void Add(Categoria entity) => _categorias.Add(entity.Id, entity);
}
