namespace GlazySkinBackend.Stroage.Entities.Models;

public class User
{
    public Guid UserId { get; set; }
    public string Login { get; set; }
    public string Salt { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }
    public string PasswordHash { get; set; }
}