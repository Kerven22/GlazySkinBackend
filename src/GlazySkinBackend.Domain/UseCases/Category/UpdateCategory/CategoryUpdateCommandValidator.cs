using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategory;

public class CategoryUpdateCommandValidator:AbstractValidator<CategoryUpdateCommand>
{
    public CategoryUpdateCommandValidator()
    {
        RuleFor(c => c.title).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
    }
}