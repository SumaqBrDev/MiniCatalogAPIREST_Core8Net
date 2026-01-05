using System;
using System.Collections.Generic;
using System.Linq;
using MiniCatalogo.Domain.Entities;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly List<Produto> _produtos = new();
    // Optimization: Use a dictionary for O(1) lookup to check for duplicate product names within a category.
    private readonly Dictionary<Guid, HashSet<string>> _produtosPorCategoria = new();

    public IEnumerable<Produto> GetAll() => _produtos;
    public Produto? GetById(Guid id) => _produtos.FirstOrDefault(p => p.Id == id);

    public void Add(Produto entity)
    {
        _produtos.Add(entity);

        // Maintain the lookup dictionary for fast duplicate checks.
        if (!_produtosPorCategoria.ContainsKey(entity.CategoriaId))
        {
            // Using StringComparer.OrdinalIgnoreCase for case-insensitive comparison, consistent with the controller logic.
            _produtosPorCategoria[entity.CategoriaId] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }
        _produtosPorCategoria[entity.CategoriaId].Add(entity.Nome.Trim());
    }

    public bool JaExiste(Guid categoriaId, string nome)
    {
        // This is now an O(1) operation, a significant improvement over the previous O(n) scan.
        return _produtosPorCategoria.ContainsKey(categoriaId) &&
               _produtosPorCategoria[categoriaId].Contains(nome.Trim());
    }
}
