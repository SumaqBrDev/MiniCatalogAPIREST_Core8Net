using FluentValidation;
using MiniCatalogo.Application.DTOs;
using MiniCatalogo.Infrastructure.Repositories;

namespace MiniCatalogo.Application.Validators
{
	public class ProdutoCreateDtoValidator : AbstractValidator<ProdutoCreateDto>
	{
		public ProdutoCreateDtoValidator(IRepository<MiniCatalogo.Domain.Entities.Categoria> categoriaRepo)
		{
			RuleFor(x => x.Nome)
				.NotEmpty()
				.MaximumLength(100);
			RuleFor(x => x.PrecoUnitario)
				.GreaterThan(0)
				.WithMessage("O preço unitário deve ser maior que zero.");
			RuleFor(x => x.CategoriaId)
				.Must(id => categoriaRepo.GetById(id) != null);
		}
	}
}