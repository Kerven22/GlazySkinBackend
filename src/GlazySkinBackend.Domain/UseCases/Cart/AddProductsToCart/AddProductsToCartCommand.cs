namespace GlazySkin.Domain.UseCases.Cart.AddProductsToCart;

public record AddProductsToCartCommand(IList<Guid> productsIds); 