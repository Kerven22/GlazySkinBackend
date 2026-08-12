using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Category.Order.GetOrdersByUser;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend.OrderTests.GetOrdersByIdTests;

public class GetOrderByUserUseCaseShould
{
    private readonly GetOrdersByUserUseCase sut;
    private readonly ISetup<IIntentionManager, bool> _intentionManagerSetup;

    public GetOrderByUserUseCaseShould()
    {
        var _validator = new Mock<IValidator<GetOrdersByUserQuery>>();
        var _getOrderStorage = new Mock<IGetOrdersStorage>();
        var _intentionManager = new Mock<IIntentionManager>(); 
        
        sut = new GetOrdersByUserUseCase(_validator.Object, _intentionManager.Object, _getOrderStorage.Object);

        var _validatorSetup = _validator
            .Setup(v => v.ValidateAsync(It.IsAny<GetOrdersByUserQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _intentionManagerSetup = _intentionManager.Setup(i => i.IsAllowed(It.IsAny<OrderIntention>())); 
    }

    [Fact]
    public void ThrowIntentionManagerException_WhenInetentionIsNotAllowed()
    {
        var query = new GetOrdersByUserQuery(Guid.Parse("45094E79-0237-41F8-92BC-FE922F7C2149"));
        _intentionManagerSetup.Returns(false);
        sut.Invoking(o => o.Handle(query, CancellationToken.None)).Should().ThrowAsync<IntentionManagerException>(); 
    }
}