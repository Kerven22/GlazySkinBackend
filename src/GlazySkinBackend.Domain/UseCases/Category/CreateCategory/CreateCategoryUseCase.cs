using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.CreateCategory;

internal class CreateCategoryUseCase:ICreateCategoryUseCase
{
    private readonly IValidator<CreateCategoryCommand> _validator;
    private readonly IIntentionManager _intentionManager; 
    private readonly ICreateCategoryStorage _storage;

    public CreateCategoryUseCase(
        IValidator<CreateCategoryCommand> validator,
        IIntentionManager intentionManager,
        ICreateCategoryStorage storage) 
    {
        _validator = validator;
        _intentionManager = intentionManager;
        _storage = storage;
    }
    public async Task<CategoryDto> Execute(CreateCategoryCommand categoryCommand, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(categoryCommand, cancellationToken);

        _intentionManager.ThrowIfForbidden(CategoryIntention.Create);
        
        var category = await _storage.CreateCategory(categoryCommand.Name, cancellationToken);

        return category; 
    }
}