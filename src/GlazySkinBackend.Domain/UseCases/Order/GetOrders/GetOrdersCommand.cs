using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order.GetOrders;

public record GetOrdersCommand():IRequest<IEnumerable<OrderDto>>;
