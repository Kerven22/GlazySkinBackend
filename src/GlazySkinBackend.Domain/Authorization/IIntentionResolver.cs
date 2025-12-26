using GlazySkin.Domain.Authentication;

namespace GlazySkin.Domain.Authorization;

public interface IIntentionResolver
{
    
}

public interface IIntentionResolver<TIntention> : IIntentionResolver
{
    bool IsAllowed<TIntention>(TIntention intention, IIdentity identity);
    bool IsAllowed<TIntention, TObject>(TIntention intention, IIdentity identity, TObject target);
}