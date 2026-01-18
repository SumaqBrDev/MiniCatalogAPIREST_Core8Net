using MiniCatalogo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniCatalogo.Infrastructure.Repositories;

public class ProdutoRepository : IRepository<Produto>
{
    // Optimization: Dictionary for O(1) lookups by ID
    private readonly Dictionary<Guid, Produto> _produtos = new();
    public IEnumerable<Produto> GetAll() => _produtos.Values;
    public Produto? GetById(Guid id) => _produtos.TryGetValue(id, out var produto) ? produto : null;
    public void Add(Produto entity) => _produtos[entity.Id] = entity;
}
