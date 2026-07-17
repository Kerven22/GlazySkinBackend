namespace GlazySkin.Domain.UseCases.Cart.AddProductToCart;

public interface IAddProductToCartUseCase
{
    Task<Guid> Execute (AddProductToCartCommand request, CancellationToken cancellationToken); 
}