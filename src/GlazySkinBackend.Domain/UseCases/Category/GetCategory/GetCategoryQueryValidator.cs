using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Category.GetCategory;

internal class GetCategoryQueryValidator:AbstractValidator<GetCategoryQuery>
{
    public GetCategoryQueryValidator()
    {
        RuleFor(c => c.CategoryId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
    }
}