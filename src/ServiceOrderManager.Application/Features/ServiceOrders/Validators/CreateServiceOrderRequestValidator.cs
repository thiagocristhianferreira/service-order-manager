using FluentValidation;
using ServiceOrderManager.Application.Features.ServiceOrders.Dtos;

namespace ServiceOrderManager.Application.Features.ServiceOrders.Validators;

public class CreateServiceOrderRequestValidator : AbstractValidator<CreateServiceOrderRequest>
{
    public CreateServiceOrderRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .MaximumLength(150);

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("A descrição é obrigatória.")
            .MaximumLength(2000);

        RuleFor(x => x.CustomerId)
            .NotEmpty().WithMessage("O cliente é obrigatório.");
    }
}

public class UpdateStatusRequestValidator : AbstractValidator<UpdateStatusRequest>
{
    public UpdateStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status inválido.");

        RuleFor(x => x.Comment)
            .MaximumLength(500);
    }
}
