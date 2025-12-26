using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.GetCategory;

internal class GetCategoryUseCase:IGetCategoryUseCase
{
    private readonly IValidator<GetCategoryCommand> _validator;
    private readonly IGetCategoryStorage _getCategoryStorage; 
    public GetCategoryUseCase(
        IValidator<GetCategoryCommand> validator,
        IGetCategoryStorage getCategoryStorage)
    {
        _validator = validator;
        _getCategoryStorage = getCategoryStorage; 
    }
    

    public async Task<CategoryDto> Execute(GetCategoryCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
            
        var categoryDto = await _getCategoryStorage.GetGategory(command.CategoryId, cancellationToken);
        
        if (categoryDto is null)
            throw new CategoryNotFoundException(command.CategoryId); 

        return categoryDto; 
    }
}