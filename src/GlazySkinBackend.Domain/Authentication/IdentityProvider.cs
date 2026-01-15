namespace GlazySkin.Domain.Authentication;

public class IdentityProvider:IIdentityProvider, IIdentitySetter
{
    public IIdentity Current { get; set; }
}