using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Product.DeleteProduct;

internal class DeleteProductCommandValidator:AbstractValidator<DeleteProductCommand>
{
    public DeleteProductCommandValidator()
    {
        RuleFor(c => c.CategoryId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.ProductId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
    }
}