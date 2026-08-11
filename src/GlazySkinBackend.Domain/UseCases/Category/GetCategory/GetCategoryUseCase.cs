using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.GetCategory;

internal class GetCategoryUseCase:IRequestHandler<GetCategoryQuery, CategoryDto>
{
    private readonly IValidator<GetCategoryQuery> _validator;
    private readonly IIntentionManager _intentionManager;
    private readonly IGetCategoryStorage _getCategoryStorage; 
    public GetCategoryUseCase(
        IValidator<GetCategoryQuery> validator,
        IIntentionManager intentionManager,
        IGetCategoryStorage getCategoryStorage)
    {
        _validator = validator;
        _intentionManager = intentionManager; 
        _getCategoryStorage = getCategoryStorage; 
    }
    

    public async Task<CategoryDto> Handle(GetCategoryQuery query, CancellationToken cancellationToken)
    {
            await _validator.ValidateAndThrowAsync(query, cancellationToken);

            _intentionManager.ThrowIfForbidden(CategoryIntention.Get);
            
            var categoryDto = await _getCategoryStorage.CategoryExists(query.CategoryId, cancellationToken);
        
            if (!categoryDto)
                throw new CategoryNotFoundException(query.CategoryId); 
            
            return await _getCategoryStorage.GetCategory(query.CategoryId, cancellationToken);
    }
}