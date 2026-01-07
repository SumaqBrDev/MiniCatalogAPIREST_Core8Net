using MiniCatalogo.Domain.Entities; 
namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    private readonly List<Categoria> _categorias = new();
    public IEnumerable<Categoria> GetAll() => _categorias;
    public Categoria? GetById(Guid id) => _categorias.FirstOrDefault(c => c.Id == id);
    public void Add(Categoria entity) => _categorias.Add(entity);
    public bool Exists(Func<Categoria, bool> predicate) => _categorias.Any(predicate);
}
