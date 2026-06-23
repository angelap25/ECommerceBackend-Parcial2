using FluentValidation;
using ECommerce.Application.Features.Orders.Commands;

namespace ECommerce.Application.Features.Orders.Validators;

public class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("El ID del usuario es obligatorio");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("La orden debe tener al menos un producto");

        // Valida cada elemento de la lista — FluentValidation indexa: Items[0].Quantity
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .NotEmpty()
                .WithMessage("El ID del producto es obligatorio");

            item.RuleFor(i => i.Quantity)
                .InclusiveBetween(1, 100)
                .WithMessage("La cantidad debe estar entre 1 y 100");
        });
    }
}
