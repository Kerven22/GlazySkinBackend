using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.DeleteProductsFromCart;

public record DeleteProductsFromCartCommand(Guid cartId):IRequest;