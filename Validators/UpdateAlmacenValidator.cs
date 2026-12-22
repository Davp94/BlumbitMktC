using BlumbitMktC.Dto;
using FluentValidation;

namespace BlumbitMktC.Validators;

public class UpdateAlmacenValidator : AbstractValidator<UpdateAlmacenDto>
{
    public UpdateAlmacenValidator()
    {
        RuleFor(dto => dto.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(dto => dto.Codigo).MaximumLength(100);
        RuleFor(dto => dto.SucursalId).GreaterThan(0);
    }
}
