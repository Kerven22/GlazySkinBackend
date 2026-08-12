using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.Order.GetOrdersByPeriod;

public class GetOrdersByPeriodUseCase(
    IValidator<GetOrdersByPeriodQuery> _validator,
    IIntentionManager _intentionManager,
    IGetOrdersStorage _storage)
    :IRequestHandler<GetOrdersByPeriodQuery, IEnumerable<OrderDto>>
{
    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersByPeriodQuery request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        
        _intentionManager.ThrowIfForbidden(OrderIntention.Get);
        
        return await _storage.GetOrdersInInterval(request.StartDate, request.EndDate, cancellationToken); 
    }
}