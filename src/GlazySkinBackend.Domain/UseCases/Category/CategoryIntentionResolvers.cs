using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category;

namespace GlazySkin.Domain.UseCases.Category;

internal class CategoryIntentionResolvers:IIntentionResolver<CategoryIntention>
{
    public bool IsAllowed(CategoryIntention intention, IIdentity identity)
    {
        return intention switch
        {
            CategoryIntention.Get => true,
            CategoryIntention.Create => identity.IsAuthenticate(),
            CategoryIntention.Delete => identity.IsAuthenticate(),
            CategoryIntention.Update => identity.IsAuthenticate(),
            _=> false
        };
    }
    

    public bool IsAllowed<TIntention, TObject>(TIntention intention, IIdentity identity, TObject target)
    {
        throw new NotImplementedException();
    }
}