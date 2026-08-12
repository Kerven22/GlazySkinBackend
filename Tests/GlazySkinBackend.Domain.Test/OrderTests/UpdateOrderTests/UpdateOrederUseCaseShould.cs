using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Order.UpdateOrder;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend.OrderTests.UpdateOrderTests;

public class UpdateOrederUseCaseShould
{
    private readonly UpdateOrderUseCase sut;
    private readonly ISetup<IIntentionManager, bool> _intentionManagerSetup;

    public UpdateOrederUseCaseShould()
    {
        var _validator = new Mock<IValidator<UpdateOrderCommand>>();
        var _intentionManager = new Mock<IIntentionManager>();
        var _updateOrderStorage = new Mock<IUpdateOrderStorage>();
        sut = new UpdateOrderUseCase(_validator.Object, _intentionManager.Object, _updateOrderStorage.Object);

        _validator.Setup(v => v.ValidateAsync(It.IsAny<UpdateOrderCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _intentionManagerSetup = _intentionManager.Setup(i => i.IsAllowed(It.IsAny<OrderIntention>())); 
    }

    [Fact]
    public void ThrowIntentionMangerException_WhenIntentionIsNotAllowed()
    {
        var command = new UpdateOrderCommand(Guid.Parse("B68FF96D-FD4D-41D1-A60E-9D6EA4F73DA4"), 
            Guid.Parse("332532AF-90A2-435D-821A-00724FB1DAB0"), 
            Guid.Parse("138CD5CE-0ED3-476F-A91A-52CC507B8DF7"),
            Guid.Parse("D12D4DDE-97BF-4AF7-8442-699F679C86E7"));
        
        _intentionManagerSetup.Returns(false);

        sut.Invoking(o => o.Handle(command, CancellationToken.None)).Should().ThrowAsync<IntentionManagerException>(); 
    }
}