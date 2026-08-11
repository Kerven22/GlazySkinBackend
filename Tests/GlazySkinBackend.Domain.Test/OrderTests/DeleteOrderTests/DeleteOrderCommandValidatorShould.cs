using FluentAssertions;
using GlazySkin.Domain.UseCases.Order.DeleteOreder;

namespace GlazySkinBackend.OrderTests.DeleteOrderTests;

public class DeleteOrderCommandValidatorShould
{
    private readonly DeleteOrderCommandValidator sut;

    public DeleteOrderCommandValidatorShould()
    {
        sut = new DeleteOrderCommandValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new DeleteOrderCommand(Guid.Parse("B15E8F99-9EA6-4B68-8A83-86EFD9C5ACC3"));
        yield return new object[] { command with { OrderId = Guid.Empty } }; 
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFailure_WhenCommandIsInvalid(DeleteOrderCommand command)
    {
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse();
    }
}