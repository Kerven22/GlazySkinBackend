namespace GlazySkin.Domain.UseCases.Cart.DeleteProductFromCart;

public interface IDeleteProductFromCartStorage
{
    Task DeleteProductFromCart(Guid cartId, Guid productId, CancellationToken cancellationToken);
    Task DecrimentProductCount(Guid cartId, Guid productId, CancellationToken cancellationToken); 
}