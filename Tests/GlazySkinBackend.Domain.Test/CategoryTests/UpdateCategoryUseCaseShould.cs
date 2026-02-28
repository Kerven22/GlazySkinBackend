using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.UpdateCategory;
using GlazySkin.Domain.UseCases.Exceptions;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend;

public class UpdateCategoryUseCaseShould
{
    private readonly UpdateCategoryUseCase sut;
    private readonly Mock<IIntentionManager> intentionManager;
    private readonly ISetup<IIntentionManager, bool> intentionManagerSetup;
    private readonly Mock<IGetCategoryStorage> getCategoryStorage;

    public UpdateCategoryUseCaseShould()
    {
        var validator = new Mock<IValidator<UpdateCategoryCommand>>();
        var validatorSetup = validator.Setup(v =>
                v.ValidateAsync(It.IsAny<UpdateCategoryCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        
        intentionManager = new Mock<IIntentionManager>();
        intentionManagerSetup = intentionManager.Setup(i => i.IsAllowed(It.IsAny<CategoryIntention>()));
        
        getCategoryStorage = new Mock<IGetCategoryStorage>();
        
        var storage = new Mock<IUpdateCategoryStorage>(); 
        
        sut = new UpdateCategoryUseCase(validator.Object, intentionManager.Object, getCategoryStorage.Object, storage.Object); 
    }

    [Fact]
    public async Task ThrowIntentionManagerException_WhenActionIsNotAllowed()
    {
        var categoryId = Guid.Parse("10B7C1F1-B3E9-4721-B4EC-6C6F186881DF");
        var title = "Anti_Test";
        var command = new UpdateCategoryCommand(categoryId, title);

        intentionManagerSetup.Returns(false);

        await sut.Invoking(u => u.Handle(command, CancellationToken.None)).Should()
            .ThrowAsync<IntentionManagerException>(); 
        intentionManager.Verify(i=>i.IsAllowed(CategoryIntention.Update));
    }

    [Fact]
    public async Task ThrowCategoryNotFoundException_WhenMatchingCategoryNotFound()
    {
        var categoryId = Guid.Parse("10B7C1F1-B3E9-4721-B4EC-6C6F186881DF");
        var title = "Anti_Test";
        var command = new UpdateCategoryCommand(categoryId, title);

        intentionManagerSetup.Returns(true);
        await sut.Invoking(u => u.Handle(command, CancellationToken.None)).Should()
            .ThrowAsync<CategoryNotFoundException>();
        getCategoryStorage.Verify(g=>g.CategoryExists(categoryId,It.IsAny<CancellationToken>()));
    }
}
