using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Order.CreateOrder;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend.OrderTests.CreateOrderTests;

public class CreateOrderUseCaseShould
{
    private readonly Mock<IIntentionManager> _intentionManager;
    private readonly Mock<ICreateOrderStorage> _createOrderStorage;
    private readonly CreateOrderUseCase sut;
    private readonly ISetup<IValidator<CreateOrderCommand>, Task<ValidationResult>> _validatorSetup;
    private readonly ISetup<IIntentionManager, bool> _intentionManagerSetup;

    public CreateOrderUseCaseShould()
    {
        var _validator = new Mock<IValidator<CreateOrderCommand>>();
        _intentionManager = new Mock<IIntentionManager>();
        _createOrderStorage = new Mock<ICreateOrderStorage>();
        sut = new CreateOrderUseCase(_validator.Object, _intentionManager.Object, _createOrderStorage.Object);

        _validatorSetup = _validator.Setup(s => 
            s.ValidateAsync(It.IsAny<CreateOrderCommand>(), It.IsAny<CancellationToken>()));
        _intentionManagerSetup = _intentionManager.Setup(s => s.IsAllowed(It.IsAny<OrederIntention>()));
    }

    [Fact]
    public void ThrowIntentionManagerException_WhenIntentionIsNotAllowed()
    {
        var command = new CreateOrderCommand(Guid.Parse("F583416D-76CB-4A68-9740-7CC4C6E8810B"),
            new List<CreateOrderItemCommand>()
            {
                new CreateOrderItemCommand()
                {
                    ProductId = Guid.Parse("9A49D038-9CAA-4BAF-9CC6-38AEB61B3568"),
                    Quantity = 1,
                }
            }); 
        _validatorSetup.ReturnsAsync(new ValidationResult());
        _intentionManagerSetup.Returns(false);
        sut.Invoking(s => s.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<IntentionManagerException>(); 
    }
}