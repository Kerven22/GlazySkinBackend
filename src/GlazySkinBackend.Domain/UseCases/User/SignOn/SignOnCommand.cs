namespace GlazySkin.Domain.UseCases.User.SignOn;

public record SignOnCommand(
    string Login,
    string Password,
    
    string FirstName,
    string SecondName,
    string PhoneNumer,
    string Email,
    int Age);