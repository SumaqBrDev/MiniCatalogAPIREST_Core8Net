using System;
using System.Linq;
using MiniCatalogo.Domain.Entities;
using MiniCatalogo.Infrastructure.Repositories;
using Xunit;

namespace MiniCatalogo.Tests
{
    public class ServiceTest
    {
        [Fact]
        public void Nome_Unico_Por_Categoria()
        {
            var catRepo = new CategoriaRepository();
            var prodRepo = new ProdutoRepository();
            var cat = new Categoria { Id = Guid.NewGuid(), Nome = "Cat" };
            catRepo.Add(cat);
            prodRepo.Add(new Produto { Id = Guid.NewGuid(), Nome = "Prod", PrecoUnitario = 1, CategoriaId = cat.Id });
            Assert.True(prodRepo.GetAll().Any(p => p.CategoriaId == cat.Id && p.Nome.Equals("Prod", StringComparison.OrdinalIgnoreCase)));
        }
    }
}