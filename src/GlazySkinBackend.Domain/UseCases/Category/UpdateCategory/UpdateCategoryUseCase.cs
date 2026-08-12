using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategory;

internal class UpdateCategoryUseCase(
    IValidator<UpdateCategoryCommand> _validator,
    IIntentionManager _intentionManager,
    ICheckingCategoryExists _checkingCategoryExists, 
    IUpdateCategoryStorage  _storage):IRequestHandler<UpdateCategoryCommand, CategoryDto>
{
    
    public async Task<CategoryDto> Handle (UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
         await _validator.ValidateAndThrowAsync(command, cancellationToken);

        _intentionManager.ThrowIfForbidden(CategoryIntention.Update);

        await _checkingCategoryExists.ThrowIfDoesntExists(command.categoyId, cancellationToken); 

        return await _storage.UpdateCategory(command.categoyId, command.title, cancellationToken);
    }
}