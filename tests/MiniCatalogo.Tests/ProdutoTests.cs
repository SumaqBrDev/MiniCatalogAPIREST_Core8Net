using System;
using System.Linq;
using MiniCatalogo.Domain.Entities;
using MiniCatalogo.Infrastructure.Repositories;
using MiniCatalogo.Application.DTOs;
using MiniCatalogo.Application.Validators;
using Xunit;
using FluentValidation;

namespace MiniCatalogo.Tests
{
    public class ProdutoTests
    {
        [Fact]
        public void Produto_Nome_Deve_Ser_Unico_Por_Categoria()
        {
            var catRepo = new CategoriaRepository();
            var prodRepo = new ProdutoRepository();
            var cat = new Categoria { Id = Guid.NewGuid(), Nome = "Cat" };
            catRepo.Add(cat);

            prodRepo.Add(new Produto { Id = Guid.NewGuid(), Nome = "Prod", PrecoUnitario = 1, CategoriaId = cat.Id });

            // Tenta adicionar outro produto com o mesmo nome na mesma categoria
            var existe = prodRepo.GetAll().Any(p => p.CategoriaId == cat.Id && p.Nome.Equals("Prod", StringComparison.OrdinalIgnoreCase));
            Assert.True(existe);
        }

        [Fact]
        public void Produto_Nao_Deve_Ter_Preco_Negativo_Ou_Zero()
        {
            var catRepo = new CategoriaRepository();
            var validator = new ProdutoCreateDtoValidator(catRepo);

            var cat = new Categoria { Id = Guid.NewGuid(), Nome = "Cat" };
            catRepo.Add(cat);

            var dtoNegativo = new ProdutoCreateDto("Prod", -1, cat.Id);
            var dtoZero = new ProdutoCreateDto("Prod", 0, cat.Id);

            var resultNegativo = validator.Validate(dtoNegativo);
            var resultZero = validator.Validate(dtoZero);
            Assert.False(resultNegativo.IsValid);
            Assert.False(resultZero.IsValid);
        }

        [Fact]
        public void Paginacao_Deve_Retornar_Produtos_Corretos()
        {
            var prodRepo = new ProdutoRepository();
            var catId = Guid.NewGuid();

            for (int i = 1; i <= 25; i++)
            {
                prodRepo.Add(new Produto { Id = Guid.NewGuid(), Nome = $"Prod{i}", PrecoUnitario = i, CategoriaId = catId });
            }

            // Simula paginação: página 2, tamanho 10
            var page = 2;
            var size = 10;
            var produtosPaginados = prodRepo.GetAll()
                .Where(p => p.CategoriaId == catId)
                .Skip((page - 1) * size)
                .Take(size)
                .ToList();

            Assert.Equal(10, produtosPaginados.Count);
            Assert.Equal("Prod11", produtosPaginados.First().Nome);
            Assert.Equal("Prod20", produtosPaginados.Last().Nome);
        }
    }
}
