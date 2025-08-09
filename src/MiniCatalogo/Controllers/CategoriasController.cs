using Microsoft.AspNetCore.Mvc;
using MiniCatalogo.Application.DTOs;
using MiniCatalogo.Domain.Entities;
using MiniCatalogo.Infrastructure.Repositories;

namespace MiniCatalogo.Controllers;

[ApiController]
[Route("categorias")]
public class CategoriasController : ControllerBase
{
    private readonly IRepository<Categoria> _repo;

    public CategoriasController(IRepository<Categoria> repo) => _repo = repo;

    [HttpGet]
    public IActionResult Get() => Ok(_repo.GetAll());

    [HttpPost]
    public IActionResult Post(CategoriaCreateDto dto)
    {
        var cat = new Categoria { Id = Guid.NewGuid(), Nome = dto.Nome };

        if (_repo.GetAll().Any(p => p.Id == cat.Id || p.Nome.Trim().Equals(dto.Nome.Trim(), StringComparison.OrdinalIgnoreCase)))
            return Conflict("Categoria já existe.");

        _repo.Add(cat);
        return CreatedAtAction(nameof(Get), new { id = cat.Id }, cat);
    }
}