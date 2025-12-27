using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.Authorization;

namespace GlazySkin.Domain.UseCases.Category.Order;

public class OrderIntentionResolver:IIntentionResolver<OrederIntention>
{
    public bool IsAllowed<TIntention>(TIntention intention, IIdentity identity)
    {
        return intention switch
        {
            OrederIntention.Get => identity.IsAuthenticate(),
            OrederIntention.Create => identity.IsAuthenticate(),
            OrederIntention.Update => identity.IsAuthenticate(),
            OrederIntention.Delete => identity.IsAuthenticate(),
        };
    }

    public bool IsAllowed<TIntention, TObject>(TIntention intention, IIdentity identity, TObject target)
    {
        throw new NotImplementedException();
    }
}