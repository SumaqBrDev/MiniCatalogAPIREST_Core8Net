namespace MiniCatalogo.Application.DTOs;

public record ProdutoCreateDto(string Nome, decimal PrecoUnitario, Guid CategoriaId);