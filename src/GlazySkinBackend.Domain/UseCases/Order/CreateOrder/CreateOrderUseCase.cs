using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order.CreateOrder;

internal class CreateOrderUseCase(
    IValidator<CreateOrderCommand> _validator,
    IIntentionManager _intentionManager,
    ICreateOrderStorage _storage):IRequestHandler<CreateOrderCommand, OrderDto>
{

    public async Task<OrderDto> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        
        //_intentionManager.ThrowIfForbidden(OrederIntention.Create);
        
        return await _storage.CreateOrder(command.UserId, command.Items, cancellationToken); 
    }
}