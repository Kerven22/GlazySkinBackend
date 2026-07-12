using GlazySkin.Domain.UseCases.Cart;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;
using GlazySkinBackend.Stroage.Storages;

namespace GlazySkinBackend.Storage.Storages.CartStorage;

internal class CreateCartStorage(
    IGuidFactory _guidFactory,
    GlazySkinDbContext _dbContext):ICreateCartStorage
{
    public async Task<Guid> CreateCart(Guid userId, CancellationToken cancellationToken)
    {
        var cartId = _guidFactory.Create;
        var cart = new Cart { CartId = cartId, UserId = userId}; 
        await _dbContext.Carts.AddAsync(cart, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken); 
        return cartId;
    }
}