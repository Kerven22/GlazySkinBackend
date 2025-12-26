using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Product.GetProduct;

internal class GetProductQueryValidator:AbstractValidator<GetProductQuery>
{
    public GetProductQueryValidator()
    {
        RuleFor(q => q.categoryId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
        RuleFor(q => q.productId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
    }
}