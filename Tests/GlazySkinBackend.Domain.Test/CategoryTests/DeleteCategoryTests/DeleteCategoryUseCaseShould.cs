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
    private readonly ISetup<IIntentionManager, bool> _intentionManagerSetup;
    private readonly Mock<IIntentionManager> _intentionManager;
    private readonly ISetup<ICheckingCategoryExists, Task<bool>> _checkingExistsCategorySetup;
    private readonly Mock<ICheckingCategoryExists> _checkingExistsCategory;

    public DeleteCategoryUseCaseShould()
    {
        var validator = new Mock<IValidator<DeleteCategoryCommand>>();
        _intentionManager = new Mock<IIntentionManager>();
        var deleteCategoryStorage = new Mock<IDeleteCategoryStorage>();
        _checkingExistsCategory = new Mock<ICheckingCategoryExists>(); 
        
        sut = new DeleteCategoryUseCase(validator.Object, _intentionManager.Object,_checkingExistsCategory.Object, deleteCategoryStorage.Object); 
        
        validator.Setup(v => v.ValidateAsync(It.IsAny<DeleteCategoryCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        
        _intentionManagerSetup = _intentionManager.Setup(m => m.IsAllowed(It.IsAny<CategoryIntention>()));
        _checkingExistsCategorySetup =
            _checkingExistsCategory.Setup(c => c.WithId(It.IsAny<Guid>(), It.IsAny<CancellationToken>())); 

    }

    [Fact]
    public async Task ThrowIntentionManagerException_WhenActionIsNotAllowed()
    {
        var command = new DeleteCategoryCommand(Guid.Parse("39F6EF41-8349-4F02-A3FA-1247AB4B4F63"));

        _intentionManagerSetup.Returns(false);
        
        await sut.Invoking(s => s.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<IntentionManagerException>();
        _intentionManager.Verify(i=>i.IsAllowed(CategoryIntention.Delete));
    }

    [Fact]
    public async Task ThrowCategoryNotFoundException_WhenCategoryDoesntExists()
    {
        var command = new DeleteCategoryCommand(Guid.Parse("39F6EF41-8349-4F02-A3FA-1247AB4B4F63"));

        _intentionManagerSetup.Returns(true);
        _checkingExistsCategorySetup.ReturnsAsync(false);
        
        await sut.Invoking(s => s.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<CategoryNotFoundException>();
        _checkingExistsCategory.Verify(c=>c.WithId(command.categoryId, It.IsAny<CancellationToken>()));
    }
}