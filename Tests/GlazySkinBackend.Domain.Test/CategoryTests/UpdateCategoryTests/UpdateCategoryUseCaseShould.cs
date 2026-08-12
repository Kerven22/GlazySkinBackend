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
    private readonly Mock<ICheckingCategoryExists> _checkingCategoryExists;
    private readonly ISetup<ICheckingCategoryExists, Task<bool>> _checkingCategoryExistsSetup;

    public UpdateCategoryUseCaseShould()
    {
        var validator = new Mock<IValidator<UpdateCategoryCommand>>();
        intentionManager = new Mock<IIntentionManager>();
        _checkingCategoryExists = new Mock<ICheckingCategoryExists>(); 
        var storage = new Mock<IUpdateCategoryStorage>(); 
        
        sut = new UpdateCategoryUseCase(validator.Object, intentionManager.Object, _checkingCategoryExists.Object , storage.Object); 
        
        var validatorSetup = validator.Setup(v =>
                v.ValidateAsync(It.IsAny<UpdateCategoryCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        
        intentionManagerSetup = intentionManager.Setup(i => i.IsAllowed(It.IsAny<CategoryIntention>()));

        _checkingCategoryExistsSetup = _checkingCategoryExists.Setup(c => c.WithId(It.IsAny<Guid>(), It.IsAny<CancellationToken>())); 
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
        _checkingCategoryExists.Verify(v=>v.WithId(categoryId, It.IsAny<CancellationToken>()));
    }
}
