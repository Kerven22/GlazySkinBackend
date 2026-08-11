using FluentAssertions;
using GlazySkin.Domain.UseCases.User.UpdateUser;

namespace GlazySkinBackend.UserTests.UpdateUserTests;

public class UpdateUserCommandValidatorShould
{
    private readonly UpdateUserCommandValidator sut;

    public UpdateUserCommandValidatorShould()
    {
        sut = new UpdateUserCommandValidator(); 
    }
    
    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new UpdateUserCommand(Guid.Parse("A8F8FA81-44FA-46AC-A1A1-8B2661EAF43F"),
            "FristName", "SecondName", "PhoneNumber", "Email", 25);
 
        yield return new object[] { command with { FirstName = string.Empty } }; 
        yield return new object[] { command with { SecondName = string.Empty } }; 
        yield return new object[] { command with { PhoneNumber = string.Empty } }; 
        yield return new object[] { command with { Email = string.Empty } }; 
        yield return new object[] { command with { Age = 0 } }; 
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFailure_WhenCommandIsInvalid(UpdateUserCommand command)
    {
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse();
    }
}