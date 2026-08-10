using FluentAssertions;
using GlazySkin.Domain.UseCases.Order.CreateOrder;

namespace GlazySkinBackend.OrderTests.CreateOrderTests;

public class CreateOrderCommandValidatorShould
{
    private readonly CreateOrderCommandValidator sut;

    public CreateOrderCommandValidatorShould()
    {
        sut = new CreateOrderCommandValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new CreateOrderCommand(Guid.Parse("ABA92DE2-E9A2-4A56-A851-D005FBB9804B"),
            new List<CreateOrderItemCommand>
            {
                new CreateOrderItemCommand()
                    { ProductId = Guid.Parse("E9D32102-F242-44D9-99B3-87E63F3D0235"), Quantity = 1 }
            });

        yield return new object[] { command with { UserId = Guid.Empty } };
        yield return new object[] { command with { Items = new List<CreateOrderItemCommand>() } };
        yield return new object[]
        {
            command with
            {
                Items = new List<CreateOrderItemCommand>()
                {
                    new CreateOrderItemCommand() { ProductId = Guid.Empty }
                }
            }
        }; 
        yield return new object[]
        {
            command with
            {
                Items = new List<CreateOrderItemCommand>()
                {
                    new CreateOrderItemCommand() { Quantity = 0}
                }
            }
        };
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ThrowValidationException_WhenCommandInvalid(CreateOrderCommand command)
    {
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse(); 
    }


    [Fact]
    public void ReturnSucces_WhenCommandIsValid()
    {
        var command = new CreateOrderCommand(Guid.Parse("ABA92DE2-E9A2-4A56-A851-D005FBB9804B"),
            new List<CreateOrderItemCommand>
            {
                new CreateOrderItemCommand()
                    { ProductId = Guid.Parse("E9D32102-F242-44D9-99B3-87E63F3D0235"), Quantity = 1 }
            });
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeTrue(); 
    }
}