using FluentAssertions;
using GlazySkin.Domain.UseCases.User.SignOn;

namespace GlazySkinBackend.UserTests.SignOnTests;

public class SignOnCommandValidatorShould
{
    private readonly SignOnCommandValidator sut;

    public SignOnCommandValidatorShould()
    {
        sut = new SignOnCommandValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new SignOnCommand("Login", "Password", "FristName", "SecondName", "PhoneNumber", "Email", 25);
        yield return new object[] { command with { Login = string.Empty } }; 
        yield return new object[] { command with { Password = string.Empty } }; 
        yield return new object[] { command with { FirstName = string.Empty } }; 
        yield return new object[] { command with { SecondName = string.Empty } }; 
        yield return new object[] { command with { PhoneNumber = string.Empty } }; 
        yield return new object[] { command with { Email = string.Empty } }; 
        yield return new object[] { command with { Age = 0 } }; 
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFailure_WhenCommandIsInvalid(SignOnCommand command)
    {
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse();
    }
}
