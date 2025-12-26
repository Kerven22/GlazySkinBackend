namespace GlazySkin.Domain.UseCases.User.SignIn;

public class RecognizedUser
{
    public Guid Id { get; set; }
    public byte[] PasswordHash { get; set; }
    public byte[] Salt { get; set; }
}