using BlumbitMktC.Dto;
using FluentValidation;

namespace BlumbitMktC.Validators;

public class UpdateClienteValidator : AbstractValidator<UpdateClienteDto>
{
    public UpdateClienteValidator()
    {
        RuleFor(dto => dto.NombreCompleto).NotEmpty().MaximumLength(200);
        RuleFor(dto => dto.NroIdentificacion).MaximumLength(30);
        RuleFor(dto => dto.FechaNacimiento).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .When(dto => dto.FechaNacimiento.HasValue);
        RuleFor(dto => dto.Telefono).NotEmpty().MaximumLength(20);
        RuleFor(dto => dto.Correo).MaximumLength(150)
            .EmailAddress().When(dto => !string.IsNullOrWhiteSpace(dto.Correo));
    }
}
