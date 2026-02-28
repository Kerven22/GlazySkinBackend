using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.CreateCategory;

internal class CreateCategoryUseCase:IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    private readonly IValidator<CreateCategoryCommand> _validator;
    private readonly IIntentionManager _intentionManager;
    private readonly DomainMetrics _metrics;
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
    public async Task<CategoryDto> Handle(CreateCategoryCommand categoryCommand, CancellationToken cancellationToken)
    {
             await _validator.ValidateAndThrowAsync(categoryCommand, cancellationToken);

            _intentionManager.ThrowIfForbidden(CategoryIntention.Create);
        
            return await _storage.CreateCategory(categoryCommand.Name, cancellationToken);
    }
}