using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.GetProducts;

public interface IGetProductsUseCase
{
    Task<IEnumerable<ProductDto>> Execute(GetProductsQuery query, CancellationToken cancellationToken);
}