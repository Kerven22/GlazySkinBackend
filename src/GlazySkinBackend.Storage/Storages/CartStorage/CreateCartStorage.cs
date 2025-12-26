using GlazySkin.Domain.UseCases.Cart;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;
using GlazySkinBackend.Stroage.Storages;

namespace GlazySkinBackend.Storage.Storages.CartStorage;

internal class CreateCartStorage(
    IGuidFactory _guidFactory,
    GlazySkinDbContext _dbContext):ICreateCartStorage
{
    public async Task<Guid> CreateCart(CancellationToken cancellationToken)
    {
        var cartId = _guidFactory.Create();
        var cart = new Cart { CartId = cartId }; 
        await _dbContext.Carts.AddAsync(cart, cancellationToken);
        return cartId;
    }
}