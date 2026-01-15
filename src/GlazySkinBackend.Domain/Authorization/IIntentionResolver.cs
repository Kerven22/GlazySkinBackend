using GlazySkin.Domain.Authentication;

namespace GlazySkin.Domain.Authorization;

public interface IIntentionResolver
{
    
}

public interface IIntentionResolver<in TIntention> : IIntentionResolver
{
    bool IsAllowed(TIntention intention, IIdentity identity);
    bool IsAllowed<TIntention, TObject>(TIntention intention, IIdentity identity, TObject target);
}