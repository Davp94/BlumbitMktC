using BlumbitMktC.Dto;
using FluentValidation;

namespace BlumbitMktC.Validators;

public class CreateCompraValidator : AbstractValidator<CreateCompraDto>
{
    public CreateCompraValidator()
    {
        RuleFor(dto => dto.ProveedorId).GreaterThan(0);
        RuleFor(dto => dto.UserId).GreaterThan(0);
        RuleFor(dto => dto.DescuentoTotal).GreaterThanOrEqualTo(0)
            .When(dto => dto.DescuentoTotal.HasValue);
        RuleFor(dto => dto.Detalles).NotEmpty();
        RuleForEach(dto => dto.Detalles).ChildRules(detalle =>
        {
            detalle.RuleFor(item => item.ProductoId).GreaterThan(0);
            detalle.RuleFor(item => item.AlmacenId).GreaterThan(0);
            detalle.RuleFor(item => item.Cantidad).GreaterThan(0);
            detalle.RuleFor(item => item.PrecioUnitarioCompra).GreaterThanOrEqualTo(0);
        });
    }
}
