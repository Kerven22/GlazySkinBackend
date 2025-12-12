namespace GlazySkin.Domain.Authentication;

public class IdentityProvider:IIdentityProvider
{
    public IIdentity Current => new User(Guid.Parse("FF5AFCCB-1804-48F5-8B8C-54B3B5632C2C")); 
}