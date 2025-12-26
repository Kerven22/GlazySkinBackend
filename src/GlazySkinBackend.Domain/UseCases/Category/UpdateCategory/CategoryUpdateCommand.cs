namespace GlazySkin.Domain.UseCases.Category.UpdateCategory;

public record CategoryUpdateCommand(Guid categoyId, string title);