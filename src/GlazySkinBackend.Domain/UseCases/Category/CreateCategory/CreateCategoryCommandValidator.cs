using FluentValidation;
using GlazySkin.Domain.UseCases.Category.GetCategory;

namespace GlazySkin.Domain.UseCases.Category.CreateCategory;

internal class CreateCategoryCommandValidator:AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().WithErrorCode("Name is not null!"); 
    }
}