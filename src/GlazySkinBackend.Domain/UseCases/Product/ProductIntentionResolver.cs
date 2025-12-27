using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.Authorization;

namespace GlazySkin.Domain.UseCases.Category.Product;

public class ProductIntentionResolver:IIntentionResolver<ProductIntention>
{
    public bool IsAllowed<TIntention>(TIntention intention, IIdentity identity)
    {
        return intention switch
        {
            ProductIntention.Get => true,
            ProductIntention.Delete => identity.IsAuthenticate(),
            ProductIntention.Update => identity.IsAuthenticate(),
            ProductIntention.Create => identity.IsAuthenticate(),
        };
    }

    public bool IsAllowed<TIntention, TObject>(TIntention intention, IIdentity identity, TObject target)
    {
        throw new NotImplementedException();
    }
}