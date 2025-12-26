using GlazySkin.Domain.UseCases.ProductUseCases.Models;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.CreateProduct;

public interface ICreateProductUseCase
{
    Task<ProductDto> Execute(CreateProductCommand command, CancellationToken cancellationToken); 
}