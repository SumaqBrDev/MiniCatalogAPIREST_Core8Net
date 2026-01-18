using MiniCatalogo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniCatalogo.Infrastructure.Repositories;

public class CategoriaRepository : IRepository<Categoria>
{
    // Optimization: Dictionary for O(1) lookups by ID
    private readonly Dictionary<Guid, Categoria> _categorias = new();
    public IEnumerable<Categoria> GetAll() => _categorias.Values;
    public Categoria? GetById(Guid id) => _categorias.TryGetValue(id, out var categoria) ? categoria : null;
    public void Add(Categoria entity) => _categorias[entity.Id] = entity;
}
