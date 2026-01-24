using Microsoft.AspNetCore.Mvc;
using MiniCatalogo.Application.DTOs;
using MiniCatalogo.Domain.Entities;
using MiniCatalogo.Infrastructure.Repositories;

namespace MiniCatalogo.Controllers;

[ApiController]
[Route("produtos")]
public class ProdutosController : ControllerBase
{
    private readonly IRepository<Produto> _repoProdutos;
    private readonly IRepository<Categoria> _repoCategorias;

    public ProdutosController(IRepository<Produto> repoProdutos, IRepository<Categoria> repoCategorias)
    {
        _repoProdutos = repoProdutos;
        _repoCategorias = repoCategorias;
    }

    [HttpGet]
    public IActionResult Get(Guid categoriaId, int page = 1, int size = 10)
    {
        var produtos = _repoProdutos.GetAll()
            .Where(p => p.CategoriaId == categoriaId)
            .Skip((page - 1) * size)
            .Take(size);
        return Ok(produtos);
    }

    [HttpPost]
    public IActionResult Post(ProdutoCreateDto dto)
    {
        if (_repoCategorias.GetById(dto.CategoriaId) is null) return BadRequest();

        // Optimized to avoid repeated Trim() calls inside the lambda.
        var nomeTrimmed = dto.Nome.Trim();
        if (_repoProdutos.GetAll().Any(p => p.CategoriaId == dto.CategoriaId && (p.Nome.Trim().Equals(nomeTrimmed, StringComparison.OrdinalIgnoreCase))))
            return BadRequest("O Produto já existe!");

        var prod = new Produto
        {
            Id = Guid.NewGuid(),
            Nome = dto.Nome,
            PrecoUnitario = dto.PrecoUnitario,
            CategoriaId = dto.CategoriaId
        };

        _repoProdutos.Add(prod);
        return CreatedAtAction(nameof(Get), new { categoriaId = prod.CategoriaId }, prod);
    }
}