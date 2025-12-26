using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.CreateProduct;

public interface ICreateProductStorage
{
    Task<ProductDto> CreateProduct(Guid categoryId, string name, decimal price, CancellationToken cancellationToken); 
}