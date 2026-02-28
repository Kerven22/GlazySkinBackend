using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.GetCategory;

internal class GetCategoryUseCase:IRequestHandler<GetCategoryCommand, CategoryDto>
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
    

    public async Task<CategoryDto> Handle(GetCategoryCommand command, CancellationToken cancellationToken)
    {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            _intentionManager.ThrowIfForbidden(CategoryIntention.Get);
            
            var categoryDto = await _getCategoryStorage.CategoryExists(command.CategoryId, cancellationToken);
        
            if (!categoryDto)
                throw new CategoryNotFoundException(command.CategoryId); 
            
            return await _getCategoryStorage.GetGategory(command.CategoryId, cancellationToken);
    }
}