using FluentValidation;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.CreateCategory;

internal class CreateCategoryUseCase:ICreateCategoryUseCase
{
    private readonly ICreateCategoryStorage _storage;
    private readonly IValidator<CreateCategoryCommand> _validator; 

    public CreateCategoryUseCase(ICreateCategoryStorage storage, IValidator<CreateCategoryCommand> validator)
    {
        _validator = validator; 
        _storage = storage;
    }
    public async Task<CategoryDto> Execute(CreateCategoryCommand categoryCommand, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(categoryCommand, cancellationToken);
        
        // TODO Check how try create category. IntentionManager!
        
        var category = await _storage.CreateCategory(categoryCommand.Name, cancellationToken);

        return category; 
    }
}