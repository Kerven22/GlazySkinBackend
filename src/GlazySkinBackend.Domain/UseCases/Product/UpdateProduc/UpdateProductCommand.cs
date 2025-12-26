namespace GlazySkin.Domain.UseCases.Product.UpdateProduc;

public record UpdateProductCommand(Guid CategoryId, Guid ProductId, string Name, decimal Price);