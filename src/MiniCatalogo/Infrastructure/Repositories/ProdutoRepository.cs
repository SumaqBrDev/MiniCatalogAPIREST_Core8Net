using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto> 
{ 
    private readonly List<Produto> _produtos = new(); 
    public IEnumerable<Produto> GetAll() => _produtos; 
    public Produto? GetById(Guid id) => _produtos.FirstOrDefault(p => p.Id == id); 
    public void Add(Produto entity) => _produtos.Add(entity); 
    public bool Exists(Func<Produto, bool> predicate) => _produtos.Any(predicate);
}
