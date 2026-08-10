using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order.GetOrders;

public record GetOrdersQuery():IRequest<IEnumerable<OrderDto>>;
