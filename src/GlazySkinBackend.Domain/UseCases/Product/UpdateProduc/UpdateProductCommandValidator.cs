using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Product.UpdateProduc;

internal class UpdateProductCommandValidator:AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(c => c.CategoryId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.ProductId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.Name).Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode(ValidationErrorCode.Empty)
            .MaximumLength(60).WithErrorCode("To Logng");
        RuleFor(c=>c.Price).Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode(ValidationErrorCode.Empty)
            .GreaterThanOrEqualTo(0).WithErrorCode("Product price can not be equal or less than 0");

    }
}