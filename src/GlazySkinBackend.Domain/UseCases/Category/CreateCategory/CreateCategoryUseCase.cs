using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.CreateCategory;

internal class CreateCategoryUseCase(
        IValidator<CreateCategoryCommand> _validator,
        IIntentionManager _intentionManager,
        ICheckingCategoryExists checkingCategoryExists,
        ICreateCategoryStorage _storage): IRequestHandler<CreateCategoryCommand, CategoryDto>
{

    public async Task<CategoryDto> Handle(CreateCategoryCommand categoryCommand, CancellationToken cancellationToken)
    {
             await _validator.ValidateAndThrowAsync(categoryCommand, cancellationToken);

            _intentionManager.ThrowIfForbidden(CategoryIntention.Create);

            await checkingCategoryExists.ThrowIfExists(categoryCommand.Name, cancellationToken); 
        
            return await _storage.CreateCategory(categoryCommand.Name, cancellationToken);
    }
}