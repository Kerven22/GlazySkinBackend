using GlazySkin.Domain.UseCases.User.UpdateUser;

namespace GlazySkinBackend.UserTests.SignOutTests;

public class SignOutCommandValidatorShould
{
    private readonly UpdateUserCommandValidator sut;

    public SignOutCommandValidatorShould()
    {
        sut = new UpdateUserCommandValidator();
    }   
    
    
}