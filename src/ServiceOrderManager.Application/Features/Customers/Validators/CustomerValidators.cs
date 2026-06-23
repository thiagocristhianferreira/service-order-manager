using FluentValidation;
using ServiceOrderManager.Application.Features.Customers.Dtos;

namespace ServiceOrderManager.Application.Features.Customers.Validators;

public class CreateCustomerRequestValidator : AbstractValidator<CreateCustomerRequest>
{
    public CreateCustomerRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("O nome é obrigatório.").MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().WithMessage("O e-mail é obrigatório.").EmailAddress().MaximumLength(150);
        RuleFor(x => x.Phone).MaximumLength(20);
        RuleFor(x => x.Document)
            .NotEmpty().WithMessage("O documento (CPF/CNPJ) é obrigatório.")
            .MaximumLength(20);
    }
}

public class UpdateCustomerRequestValidator : AbstractValidator<UpdateCustomerRequest>
{
    public UpdateCustomerRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("O nome é obrigatório.").MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().WithMessage("O e-mail é obrigatório.").EmailAddress().MaximumLength(150);
        RuleFor(x => x.Phone).MaximumLength(20);
        RuleFor(x => x.Document)
            .NotEmpty().WithMessage("O documento (CPF/CNPJ) é obrigatório.")
            .MaximumLength(20);
    }
}
