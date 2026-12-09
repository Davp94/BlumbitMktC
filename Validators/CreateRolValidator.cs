using System;
using BlumbitMktC.Dto;
using FluentValidation;

namespace BlumbitMktC.Validators;

public class CreateRolValidator : AbstractValidator<CreateRolDto>
{
    public void CreateRolDtoValidator()
    {
        RuleFor(x=>x.Nombre)
            .NotEmpty().WithMessage("El nombre no puede estar vacio")
            .MaximumLength(200);
        
        RuleFor(x=>x.Descripcion)
            .MaximumLength(1000);
        
        RuleFor(x=>x.PermisosIds)
            .NotEmpty().WithMessage("Debe asignar al menos un permiso");
    }
}
