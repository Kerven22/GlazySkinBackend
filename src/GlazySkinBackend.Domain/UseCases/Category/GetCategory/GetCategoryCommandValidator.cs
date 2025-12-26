using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Category.GetCategory;

internal class GetCategoryCommandValidator:AbstractValidator<GetCategoryCommand>
{
    public GetCategoryCommandValidator()
    {
        RuleFor(c => c.CategoryId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
    }
}