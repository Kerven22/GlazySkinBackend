using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.GetProduct;

public interface IGetProductUseCase
{
    Task<ProductDto> Execute(GetProductQuery query, CancellationToken cancellationToken); 
}