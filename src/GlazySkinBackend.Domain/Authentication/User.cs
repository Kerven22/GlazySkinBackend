namespace GlazySkin.Domain.Authentication;

public class User:IIdentity
{
    public User(Guid userId)
    {
        UserId = userId; 
    }
    public Guid UserId { get; }

    public static User Guest = new User(Guid.Empty);
}

public static class UserExtentions
{
    public static bool IsAllowed(this IIdentity identity) => identity.UserId != Guid.Empty;
}