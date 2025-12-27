using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.GetCategory;

internal class GetCategoryUseCase:IGetCategoryUseCase
{
    private readonly IValidator<GetCategoryCommand> _validator;
    private readonly IIntentionManager _intentionManager; 
    private readonly IGetCategoryStorage _getCategoryStorage; 
    public GetCategoryUseCase(
        IValidator<GetCategoryCommand> validator,
        IIntentionManager intentionManager,
        IGetCategoryStorage getCategoryStorage)
    {
        _validator = validator;
        _intentionManager = intentionManager; 
        _getCategoryStorage = getCategoryStorage; 
    }
    

    public async Task<CategoryDto> Execute(GetCategoryCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        _intentionManager.IsAllowed(CategoryIntention.Get);
            
        var categoryDto = await _getCategoryStorage.GetGategory(command.CategoryId, cancellationToken);
        
        if (categoryDto is null)
            throw new CategoryNotFoundException(command.CategoryId); 

        return categoryDto; 
    }
}