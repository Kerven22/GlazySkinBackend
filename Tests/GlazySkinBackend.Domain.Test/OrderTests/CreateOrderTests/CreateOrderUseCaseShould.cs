using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Models;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Order.CreateOrder;
using GlazySkinBackend.Domain.Models;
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

    [Fact]
    public async Task ReturnNewCreatedOrder_WhenOrderCreatedSuccesfully()
    {
        // Arrange
        var expectedUserId = Guid.Parse("F583416D-76CB-4A68-9740-7CC4C6E8810B");
        var expectedProductId = Guid.Parse("9A49D038-9CAA-4BAF-9CC6-38AEB61B3568");
    
        var command = new CreateOrderCommand(expectedUserId,
            new List<CreateOrderItemCommand>()
            {
                new CreateOrderItemCommand()
                {
                    ProductId = expectedProductId,
                    Quantity = 2,
                }
            }); 
        
        var expectedOrderDto = new OrderDto 
        { 
            OrderId = Guid.NewGuid(),
            UserId = expectedUserId,
            OrderCreatedAt = DateTimeOffset.UtcNow,
            Items = new List<OrderItemDto>
            {
                new OrderItemDto
                {
                    ProductId = expectedProductId,
                    Quantity = 2,
                    Price = 150.00m // 150 * 2 = 300 total
                }
            }
        };

        _validatorSetup.ReturnsAsync(new ValidationResult()); 
        _intentionManagerSetup.Returns(true); 
    
        _createOrderStorage
            .Setup(s => s.CreateOrder(expectedUserId, command.Items, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedOrderDto);

        // Act
        var result = await sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedOrderDto);
        result.TotalPrice.Should().Be(300.00m); // Дополнительно проверяем корректность расчета суммы

        _createOrderStorage.Verify(s => 
                s.CreateOrder(expectedUserId, command.Items, It.IsAny<CancellationToken>()), 
            Times.Once);
    }

}