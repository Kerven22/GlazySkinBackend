using GlazySkin.Domain.Models;

namespace GlazySkin.Domain.UseCases.Cart;

public interface ICreateCartStorage:IStorage
{
    Task<Guid> CreateCart(CancellationToken cancellationToken); 
}