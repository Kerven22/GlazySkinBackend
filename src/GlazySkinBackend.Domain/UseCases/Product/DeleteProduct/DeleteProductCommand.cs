namespace GlazySkin.Domain.UseCases.Product.DeleteProduct;

public record DeleteProductCommand(Guid CategoryId, Guid ProductId);