using MiniCatalogo.Domain.Entities;
using System;

namespace MiniCatalogo.Infrastructure.Repositories
{
    public interface IProdutoRepository : IRepository<Produto>
    {
        bool JaExiste(Guid categoriaId, string nome);
    }
}
