
namespace GlazySkin.Domain.Authentication;

public interface IIdentity
{
     Guid UserId { get; }
     
}


public static class IdentityExtention
{
     public static bool  IsAuthenticate(this IIdentity identity) => identity.UserId != Guid.Empty;
}
