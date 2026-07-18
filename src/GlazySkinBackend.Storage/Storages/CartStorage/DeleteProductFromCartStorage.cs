using GlazySkin.Domain.UseCases.Cart.DeleteProductFromCart;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.CartStorage;

internal class DeleteProductFromCartStorage(GlazySkinDbContext _dbContext):IDeleteProductFromCartStorage
{
    public async Task DeleteProductFromCart(Guid cartId, Guid productId, CancellationToken cancellationToken)
    {
        var product = await _dbContext.CartProducts
            .Where(cp => cp.CartId == cartId && cp.ProductId == productId)
            .FirstAsync(cancellationToken);

        _dbContext.CartProducts.Remove(product);
        
         await _dbContext.SaveChangesAsync(cancellationToken); 
    }

    public async Task DecrimentProductCount(Guid cartId, Guid productId, CancellationToken cancellationToken)
    {
        var product = await _dbContext.CartProducts
            .Include(c=> c.Product)
            .Where(cp => cp.CartId == cartId && cp.ProductId == productId)
            .FirstAsync(cancellationToken);

        product.Quantity -= 1 ;
        product.Price -= product.Product.Price; 
        
        await _dbContext.SaveChangesAsync(cancellationToken); 
    }
}