using GlazySkin.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.GetProductsFromCart;

public record GetProductsCommand(Guid cartId):IRequest<IEnumerable<CartProductDto>>;