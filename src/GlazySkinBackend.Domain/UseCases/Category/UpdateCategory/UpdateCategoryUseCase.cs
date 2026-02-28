using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategory;

internal class UpdateCategoryUseCase:IRequestHandler<UpdateCategoryCommand, CategoryDto>
{
    private readonly IValidator<UpdateCategoryCommand> _validator;
    private readonly IIntentionManager _intentionManager; 
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IUpdateCategoryStorage _storage;

    public UpdateCategoryUseCase(
        IValidator<UpdateCategoryCommand> validator,
        IIntentionManager intentionManager,
        IGetCategoryStorage getCategoryStorage,
        IUpdateCategoryStorage  storage)
    {
        _validator = validator;
        _intentionManager = intentionManager; 
        _getCategoryStorage = getCategoryStorage;
        _storage = storage;
    }
    
    
    public async Task<CategoryDto> Handle (UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
         await _validator.ValidateAndThrowAsync(command, cancellationToken);

        _intentionManager.ThrowIfForbidden(CategoryIntention.Update);
    
        var categoryExists = await _getCategoryStorage.CategoryExists(command.categoyId, cancellationToken);
        if (!categoryExists)
            throw new CategoryNotFoundException(command.categoyId);

        return await _storage.UpdateCategory(command.categoyId, command.title, cancellationToken);
    }
}