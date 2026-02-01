using System;
using MiniCatalogo.Domain.Entities;
using MiniCatalogo.Infrastructure.Repositories;
using Xunit;

namespace MiniCatalogo.Tests
{
    public class RepositoryPerformanceTests
    {
        [Fact]
        public void ProdutoRepository_GetById_ShouldReturnCorrectProduto()
        {
            var repo = new ProdutoRepository();
            var id = Guid.NewGuid();
            var produto = new Produto { Id = id, Nome = "Test", PrecoUnitario = 10 };
            repo.Add(produto);

            var result = repo.GetById(id);

            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
            Assert.Equal("Test", result.Nome);
        }

        [Fact]
        public void CategoriaRepository_GetById_ShouldReturnCorrectCategoria()
        {
            var repo = new CategoriaRepository();
            var id = Guid.NewGuid();
            var categoria = new Categoria { Id = id, Nome = "Test" };
            repo.Add(categoria);

            var result = repo.GetById(id);

            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
            Assert.Equal("Test", result.Nome);
        }

        [Fact]
        public void ProdutoRepository_Add_ShouldThrowOnDuplicateId()
        {
            var repo = new ProdutoRepository();
            var id = Guid.NewGuid();
            var p1 = new Produto { Id = id, Nome = "P1" };
            var p2 = new Produto { Id = id, Nome = "P2" };

            repo.Add(p1);

            Assert.Throws<ArgumentException>(() => repo.Add(p2));
        }
    }
}
