using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.Authorization;

namespace GlazySkin.Domain.UseCases.Category.Order;

public class OrderIntentionResolver:IIntentionResolver<OrderIntention>
{
    public bool IsAllowed(OrderIntention intention, IIdentity identity)
    {
        return intention switch
        {
            OrderIntention.Get => identity.IsAuthenticate(),
            OrderIntention.Create => identity.IsAuthenticate(),
            OrderIntention.Update => identity.IsAuthenticate(),
            OrderIntention.Delete => identity.IsAuthenticate(),
        };
    }

    public bool IsAllowed<TIntention, TObject>(TIntention intention, IIdentity identity, TObject target)
    {
        throw new NotImplementedException();
    }
}