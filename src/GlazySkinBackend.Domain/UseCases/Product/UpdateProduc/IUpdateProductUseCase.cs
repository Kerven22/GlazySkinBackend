using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.UpdateProduc;

public interface IUpdateProductUseCase
{
    Task<ProductDto> Execute(UpdateProductCommand command, CancellationToken cancellationToken); 
}