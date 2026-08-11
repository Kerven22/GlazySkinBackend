using FluentAssertions;
using GlazySkin.Domain.UseCases.User.DeleteUser;

namespace GlazySkinBackend.UserTests.DeleteUserTests;

public class DeleteUserCommanValidatorShould
{
    private readonly DeleteUserCommandValidator sut;

    public DeleteUserCommanValidatorShould()
    {
        sut = new DeleteUserCommandValidator();
    }

    [Fact]
    public void ReturnFailure_WhenCommandIsInvalid()
    {
        var command = new DeleteUserCommand(Guid.Empty);
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse();
    }
}