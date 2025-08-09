using FluentValidation; 
using MiniCatalogo.Application.DTOs; 

namespace MiniCatalogo.Application.Validators; 

public class CategoriaCreateDtoValidator : AbstractValidator<CategoriaCreateDto> 
{ 
    public CategoriaCreateDtoValidator() 
    { 
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(50); 
    } 
}