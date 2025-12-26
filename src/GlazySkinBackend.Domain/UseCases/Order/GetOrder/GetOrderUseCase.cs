using FluentValidation;
using GlazySkin.Domain.Models;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order;

internal class GetOrderUseCase:IGetOrderUseCase
{
    private readonly IValidator<GetOrderQuery> _validator;
    private readonly IGetOrderStorage _storage;
    
    public GetOrderUseCase(IValidator<GetOrderQuery> validator,
        IGetOrderStorage storage)
    {
        _validator = validator;
        _storage = storage; 
    }
    public async Task<OrderDto> Execute(GetOrderQuery query, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);
        
        //TODO IntentionManager
        return await _storage.GetOrder(query.OderId, cancellationToken);
    }
}