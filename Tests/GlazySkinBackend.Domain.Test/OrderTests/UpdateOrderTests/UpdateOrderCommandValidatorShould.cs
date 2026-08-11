using FluentAssertions;
using GlazySkin.Domain.UseCases.Order.UpdateOrder;

namespace GlazySkinBackend.OrderTests.UpdateOrderTests;

public class UpdateOrderCommandValidatorShould
{
    private readonly UpdateOrderCommandValidator sut;

    public UpdateOrderCommandValidatorShould()
    {
        sut = new UpdateOrderCommandValidator();
    }

    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new UpdateOrderCommand(
            Guid.Parse("A7F59958-BE07-4AF5-B23A-E03644AED19D"),
            Guid.Parse("D5C73D55-853E-4DAA-A889-D67D950DEC36"), 
            Guid.Parse("60D981CA-65D0-433C-9D63-F230D48E373A"), 
            Guid.Parse("0BC5B601-1AD0-4B2B-AD20-02E1C54EE346"));

        yield return new object[] { command with { OrderId = Guid.Empty } }; 
        yield return new object[] { command with { UserId = Guid.Empty } }; 
        yield return new object[] { command with { CategoryId = Guid.Empty } }; 
        yield return new object[] { command with { ProductId = Guid.Empty } }; 
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFailure_WhenCommandIsInvalid(UpdateOrderCommand command)
    {
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse(); 
    }
}