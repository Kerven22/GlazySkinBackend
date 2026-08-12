using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Order;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend.OrderTests.GetOrderTests;

public class GetOrderUseCaseShould
{
    private readonly GetOrderUseCase sut;
    private readonly ISetup<IIntentionManager, bool> _intentionManagerSetup;

    public GetOrderUseCaseShould()
    {
        var _validator = new Mock<IValidator<GetOrderQuery>>();
        var _intentionManager = new Mock<IIntentionManager>();
        var _getOrderStorage = new Mock<IGetOrderStorage>(); 
        sut = new GetOrderUseCase(_validator.Object, _intentionManager.Object, _getOrderStorage.Object);

        var _validatorSetup = _validator
            .Setup(v => v.ValidateAsync(It.IsAny<GetOrderQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _intentionManagerSetup = _intentionManager.Setup(i => i.IsAllowed(It.IsAny<OrderIntention>())); 
    }

    [Fact]
    public void ThrowIntentionManagerException_WhenIntentionIsNotAllowed()
    {
        var query = new GetOrderQuery(Guid.Parse("C426F7CF-D271-45F4-800C-91FADC7A616C"),
            Guid.Parse("DE0F3B16-E6F8-4DA8-8251-C73AD4E16C2C"));
        _intentionManagerSetup.Returns(false);
        sut.Invoking(o => o.Handle(query, CancellationToken.None)).Should().ThrowAsync<IntentionManagerException>(); 
    }
}