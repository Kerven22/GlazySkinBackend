namespace GlazySkin.Domain.Authentication;

public interface IIdentityProvider
{
     IIdentity Current { get; }
}
