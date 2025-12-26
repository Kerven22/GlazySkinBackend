namespace GlazySkin.Domain.UseCases.ProductUseCases.Models;

public record CreateProductCommand(Guid CategoryId, string Name, decimal price);