using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategory;

public class UpdateCategoryCommandValidator:AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(c => c.categoyId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.title)
            .NotEmpty().WithErrorCode(ValidationErrorCode.Empty)
            .MaximumLength(30).WithErrorCode("Title length cannot be greater than 30!");

    }
}