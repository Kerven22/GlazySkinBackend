using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.GetProducts;

public interface IGetProductsStorage
{
    Task<IEnumerable<ProductDto>> GetProducts(Guid categoryId, CancellationToken cancellationToken);
}