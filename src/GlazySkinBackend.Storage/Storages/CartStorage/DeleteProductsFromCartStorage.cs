using GlazySkin.Domain.UseCases.Cart.DeleteProductsFromCart;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.CartStorage;

internal class DeleteProductsFromCartStorage(GlazySkinDbContext _dbContext):IDeleteProcutsFromCartStorage
{
    public async Task DeleteProdcutsFromCart(Guid cartId, CancellationToken cancellationToken)
    {
        var prodcuts = await _dbContext.CartProducts.Where(cp => cp.CartId == cartId).ToArrayAsync(cancellationToken); 
        _dbContext.CartProducts.RemoveRange(prodcuts);
        await _dbContext.SaveChangesAsync(cancellationToken); 
    }
}