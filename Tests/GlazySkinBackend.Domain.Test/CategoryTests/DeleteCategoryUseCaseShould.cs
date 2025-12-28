using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.DeleteCategory;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Exceptions;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend;

public class DeleteCategoryUseCaseShould
{
    private readonly DeleteCategoryUseCase sut;
    private readonly ISetup<IIntentionManager, bool> intentionManagerSetup;

    public DeleteCategoryUseCaseShould()
    {
        var validator = new Mock<IValidator<DeleteCategoryCommand>>();

        validator.Setup(v => v.ValidateAsync(It.IsAny<DeleteCategoryCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        
        var intentionManager = new Mock<IIntentionManager>();
        intentionManagerSetup = intentionManager.Setup(m => m.IsAllowed(It.IsAny<CategoryIntention>()));
        var getCategoryStorage = new Mock<IGetCategoryStorage>();
        var deleteCategoryStorage = new Mock<IDeleteCategoryStorage>(); 
        sut = new DeleteCategoryUseCase(validator.Object, intentionManager.Object, getCategoryStorage.Object, deleteCategoryStorage.Object); 
    }

    [Fact]
    public async Task ThrowIntentionManagerException_WhenActionIsNotAllowed()
    {
        var command = new DeleteCategoryCommand(Guid.Parse("39F6EF41-8349-4F02-A3FA-1247AB4B4F63"));

        intentionManagerSetup.Returns(false);
        
        await sut.Invoking(s => s.Execute(command, CancellationToken.None))
            .Should().ThrowAsync<IntentionManagerException>();
    }
}