using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.CreateCategory;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Exceptions;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend;

public class CreateCategoryUseCaseShould
{
    private readonly CreateCategoryUseCase sut;
    private readonly ISetup<IIntentionManager, bool> intentionManagerSetup;
    private readonly Mock<IIntentionManager> intentionManager;

    public CreateCategoryUseCaseShould()
    {
        var validator = new Mock<IValidator<CreateCategoryCommand>>();
        intentionManager = new Mock<IIntentionManager>();
        var createCategoryStorage = new Mock<ICreateCategoryStorage>();

        var validatorSetup = validator.Setup(c =>
                c.ValidateAsync(It.IsAny<CreateCategoryCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        intentionManagerSetup = intentionManager.Setup(m => m.IsAllowed(It.IsAny<CategoryIntention>()));
        
        sut = new CreateCategoryUseCase(validator.Object, intentionManager.Object, createCategoryStorage.Object); 
    }
    
    [Fact]
    public async Task ThrowIntentionManagerException_WhenActionIsNotAllowed()
    {
        var command = new CreateCategoryCommand("Anti_Test");
        intentionManagerSetup.Returns(false);

        await sut.Invoking(c => c.Handle(command, CancellationToken.None)).Should()
            .ThrowAsync<IntentionManagerException>();
        intentionManager.Verify(i=>i.IsAllowed(CategoryIntention.Create));
    }
}