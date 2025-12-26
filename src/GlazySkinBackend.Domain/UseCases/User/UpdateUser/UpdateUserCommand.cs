namespace GlazySkin.Domain.UseCases.User.UpdateUser;

public record UpdateUserCommand(Guid UserId, string FirstName, string SecondName, string Email,string Adderss, string PhoneNumer, int Age);