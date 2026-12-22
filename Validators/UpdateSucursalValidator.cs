using BlumbitMktC.Dto;
using FluentValidation;

namespace BlumbitMktC.Validators;

public class UpdateSucursalValidator : AbstractValidator<UpdateSucursalDto>
{
    public UpdateSucursalValidator()
    {
        RuleFor(dto => dto.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(dto => dto.Direccion).NotEmpty().MaximumLength(255);
        RuleFor(dto => dto.Telefono).NotEmpty().MaximumLength(20);
        RuleFor(dto => dto.Ciudad).NotEmpty().MaximumLength(100);
    }
}
