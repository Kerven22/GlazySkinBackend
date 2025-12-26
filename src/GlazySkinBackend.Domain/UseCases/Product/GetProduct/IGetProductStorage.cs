using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.GetProduct;

public interface IGetProductStorage
{
    Task<ProductDto?> GetProduct(Guid categoryId, Guid productId, CancellationToken cancellationToken);
}