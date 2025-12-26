using FluentValidation;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.UpdateOrder;

public class UpdateOrderUseCase:IUpdateOrderUseCase
{
    private readonly IValidator<UpdateOrderCommand> _validator; 
    private readonly IUpdateOrderStorage _storage;
    
    public UpdateOrderUseCase(
        IValidator<UpdateOrderCommand> validator,
        IUpdateOrderStorage storage)
    {
        _validator = validator;
        _storage = storage; 
    }
    
    public async Task<OrderDto> Execute(UpdateOrderCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        
        //TODO IntentionManager
        
        return await _storage.UpdateOrder(command.OrderId, command.UserId, command.CategoryId, command.ProductId,
            cancellationToken);
    }
}