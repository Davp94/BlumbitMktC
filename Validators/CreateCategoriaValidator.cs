using BlumbitMktC.Dto;
using FluentValidation;

namespace BlumbitMktC.Validators;

public class CreateCategoriaValidator : AbstractValidator<CreateCategoriaDto>
{
    public CreateCategoriaValidator()
    {
        RuleFor(categoria => categoria.Nombre)
            .NotEmpty().WithMessage("El nombre no puede estar vacio")
            .MaximumLength(100);
    }
}
