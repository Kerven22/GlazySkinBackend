using FluentAssertions;
using FluentValidation;
using GlazySkin.Domain.UseCases.User.SignIn;

namespace GlazySkinBackend.UserTests.SignInTests;

public class SignInCommandValidatorShould
{
    private readonly SignInCommandValidator sut;

    public SignInCommandValidatorShould()
    {
        sut = new SignInCommandValidator(); 
    }

    public static IEnumerable<object[]> GetInvlidCommand()
    {
        var command = new SignInCommand("admin", "helloWorld");
        yield return new object[] { command with { Login = string.Empty } }; 
        yield return new object[] { command with { Password = string.Empty } }; 
    }

    [Theory]
    [MemberData(nameof(GetInvlidCommand))]
    public void ReturnFailure_WhenCommandIsInvlid(SignInCommand command)
    {
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse(); 
    }
}