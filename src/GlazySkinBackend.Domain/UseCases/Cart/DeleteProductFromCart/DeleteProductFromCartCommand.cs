using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.DeleteProductFromCart;

public record DeleteProductFromCartCommand(Guid cartId, Guid productId):IRequest;