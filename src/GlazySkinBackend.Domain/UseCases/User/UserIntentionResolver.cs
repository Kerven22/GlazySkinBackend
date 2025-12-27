using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.Authorization;

namespace GlazySkin.Domain.UseCases.User;

public class UserIntentionResolver:IIntentionResolver<UserIntention>
{
    public bool IsAllowed<TIntention>(TIntention intention, IIdentity identity)
    {
        return intention switch
        {
            UserIntention.Get => identity.IsAllowed(),
            UserIntention.Update => identity.IsAllowed(),
            UserIntention.Delete => identity.IsAllowed()
        };
    }

    public bool IsAllowed<TIntention, TObject>(TIntention intention, IIdentity identity, TObject target)
    {
        throw new NotImplementedException();
    }
}