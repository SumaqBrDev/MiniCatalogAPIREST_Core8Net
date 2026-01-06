using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Optimization: Use Dictionary for O(1) lookups instead of O(n) for List
    private readonly Dictionary<Guid, Categoria> _categorias = new();
    public IEnumerable<Categoria> GetAll() => _categorias.Values;
    public Categoria? GetById(Guid id) => _categorias.GetValueOrDefault(id);
    public void Add(Categoria entity) => _categorias.Add(entity.Id, entity);
}
