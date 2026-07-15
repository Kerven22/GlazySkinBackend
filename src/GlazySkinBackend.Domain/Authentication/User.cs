namespace GlazySkin.Domain.Authentication;

public class User:IIdentity
{
    public User(Guid userId, Guid sessionId)
    {
        UserId = userId;
        SessionId = sessionId;

    }
    public Guid UserId { get; }
    public Guid SessionId { get; }

    public static User Guest = new User(Guid.Empty, Guid.Empty);
}

public static class UserExtentions
{
    public static bool IsAllowed(this IIdentity identity) => identity.UserId != Guid.Empty;
}