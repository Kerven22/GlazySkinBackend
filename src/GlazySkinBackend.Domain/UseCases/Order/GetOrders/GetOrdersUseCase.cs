using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order.GetOrders;

internal class GetOrdersUseCase(
    IValidator<GetOrdersQuery> _validator,
    IIntentionManager _intentionManager,
    IGetOrdersStorage _storage):IRequestHandler<GetOrdersQuery, IEnumerable<OrderDto>>
{
    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        
        _intentionManager.ThrowIfForbidden(OrderIntention.Get);
        
        return await _storage.GetOrders(cancellationToken); 
    }
}