namespace GlazySkin.Domain.UseCases.Cart.DeleteProductsFromCart;

public interface IDeleteProcutsFromCartStorage
{
    Task DeleteProdcutsFromCart(Guid cartId, CancellationToken cancellationToken); 
}