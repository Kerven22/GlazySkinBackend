using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order.UpdateOrder;

public class UpdateOrderUseCase:IRequestHandler<UpdateOrderCommand, OrderDto>
{
    private readonly IValidator<UpdateOrderCommand> _validator;
    private readonly IIntentionManager _intentionManager;
    private readonly IUpdateOrderStorage _storage;
    
    public UpdateOrderUseCase(
        IValidator<UpdateOrderCommand> validator,
        IIntentionManager intentionManager,
        IUpdateOrderStorage storage)
    {
        _validator = validator;
        _intentionManager = intentionManager; 
        _storage = storage; 
    }
    
    public async Task<OrderDto> Handle(UpdateOrderCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        
        _intentionManager.ThrowIfForbidden(OrederIntention.Update);
        
        return await _storage.UpdateOrder(command.OrderId, command.UserId, command.CategoryId, command.ProductId,
            cancellationToken);
    }
}