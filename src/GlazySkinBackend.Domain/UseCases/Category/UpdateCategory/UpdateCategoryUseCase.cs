using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategory;

internal class UpdateCategoryUseCase:IUpdateCategoryUseCase
{
    private readonly IValidator<CategoryUpdateCommand> _validator;
    private readonly IIntentionManager _intentionManager; 
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IUpdateCategoryStorage _storage;

    public UpdateCategoryUseCase(
        IValidator<CategoryUpdateCommand> validator,
        IIntentionManager intentionManager,
        IGetCategoryStorage getCategoryStorage,
        IUpdateCategoryStorage  storage)
    {
        _validator = validator;
        _intentionManager = intentionManager; 
        _getCategoryStorage = getCategoryStorage;
        _storage = storage;
    }
    
    
    public async Task<CategoryDto> Execute(CategoryUpdateCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        _intentionManager.IsAllowed(CategoryIntention.Update);
        
        var categoryExists = await _getCategoryStorage.CategoryExists(command.categoyId, cancellationToken);
        if (!categoryExists)
            throw new Exception("Category not exists!");

        return await _storage.UpdateCategory(command.categoyId, command.title, cancellationToken);
    }
}