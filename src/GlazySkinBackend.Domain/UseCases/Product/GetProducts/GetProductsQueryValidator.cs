using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Product.GetProduct;

namespace GlazySkin.Domain.UseCases.Product.GetProducts;

internal class GetProductsQueryValidator:AbstractValidator<GetProductsQuery>
{
    public GetProductsQueryValidator()
    {
        RuleFor(q => q.categoryId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
    }
}