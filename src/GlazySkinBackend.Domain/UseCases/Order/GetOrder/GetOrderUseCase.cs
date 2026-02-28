using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order;

internal class GetOrderUseCase:IRequestHandler<GetOrderQuery, OrderDto>
{
    private readonly IValidator<GetOrderQuery> _validator;
    private readonly IIntentionManager _intentionManager;
    private readonly IGetOrderStorage _storage;
    
    public GetOrderUseCase(
        IValidator<GetOrderQuery> validator,
        IIntentionManager intentionManager,
        IGetOrderStorage storage)
    {
        _validator = validator;
        _intentionManager = intentionManager;
        _storage = storage; 
    }
    public async Task<OrderDto> Handle(GetOrderQuery query, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);
        _intentionManager.ThrowIfForbidden(OrederIntention.Get);
        return await _storage.GetOrder(query.OderId, cancellationToken);
    }
}