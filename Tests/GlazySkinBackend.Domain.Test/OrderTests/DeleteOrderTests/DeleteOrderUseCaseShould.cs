using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Order.DeleteOreder;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend.OrderTests.DeleteOrderTests;

public class DeleteOrderUseCaseShould
{
    private readonly DeleteOrderUseCase sut;
    private readonly ISetup<IIntentionManager, bool> _intentionManagerSetup;

    public DeleteOrderUseCaseShould()
    {
        var _validator = new Mock<IValidator<DeleteOrderCommand>>();
        var _intentionManager = new Mock<IIntentionManager>();
        var _deleteStorage = new Mock<IDeleteOrderStorage>();
        
        sut = new DeleteOrderUseCase(_validator.Object, _intentionManager.Object, _deleteStorage.Object);

        var _validatorSetup = _validator.Setup(v => v.ValidateAsync(
            It.IsAny<DeleteOrderCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());
        _intentionManagerSetup = _intentionManager.Setup(im => im.IsAllowed(It.IsAny<OrderIntention>()));
    }

    [Fact]
    public void ThrowIntentionManagerException_WhenIntentionIsNotAllowed()
    {
        var deleteCommand = new DeleteOrderCommand(Guid.Parse("54451160-5A3D-4BF6-AAF8-4CB9AF126DEC")); 
        _intentionManagerSetup.Returns(false);
        sut.Invoking(o => o.Handle(deleteCommand, CancellationToken.None)).Should()
            .ThrowAsync<IntentionManagerException>(); 
    }
}