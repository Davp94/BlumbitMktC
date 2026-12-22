using BlumbitMktC.Dto;
using FluentValidation;

namespace BlumbitMktC.Validators;

public class CreateProveedorValidator : AbstractValidator<CreateProveedorDto>
{
    public CreateProveedorValidator()
    {
        RuleFor(dto => dto.RazonSocial).NotEmpty().MaximumLength(255);
        RuleFor(dto => dto.NroIdentificacion).MaximumLength(30);
        RuleFor(dto => dto.Contacto).NotEmpty().MaximumLength(100);
        RuleFor(dto => dto.Telefono).NotEmpty().MaximumLength(20);
        RuleFor(dto => dto.Correo).MaximumLength(150)
            .EmailAddress().When(dto => !string.IsNullOrWhiteSpace(dto.Correo));
    }
}
