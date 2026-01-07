namespace MiniCatalogo.Infrastructure.Repositories;

public interface IRepository<T>
{
    IEnumerable<T> GetAll();
    T? GetById(Guid id);
    void Add(T entity);
    bool Exists(Func<T, bool> predicate);
}
