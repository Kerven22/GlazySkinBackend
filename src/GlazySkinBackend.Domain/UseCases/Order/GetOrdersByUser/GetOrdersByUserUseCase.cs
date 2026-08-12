using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.Order.GetOrdersByUser;

public class GetOrdersByUserUseCase(
    IValidator<GetOrdersByUserQuery> _validator,
    IIntentionManager _intentionManager, 
    IGetOrdersStorage _storage):IRequestHandler<GetOrdersByUserQuery, IEnumerable<OrderDto>>
{
    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersByUserQuery request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        _intentionManager.ThrowIfForbidden(OrderIntention.Get);
        return await _storage.GetOrderForUser(request.userId, cancellationToken); 
    }
}